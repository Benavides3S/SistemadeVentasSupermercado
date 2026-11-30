using System.Net;
using SistemadeVentasSupermercado.Tests.Infraestructura;

namespace SistemadeVentasSupermercado.Tests
{
    /// <summary>
    /// Página de acceso denegado (/Error/403): a ella redirige la cookie cuando [CustomAuthorize] niega.
    /// Antes no existía y el navegador mostraba una página en blanco (404).
    /// </summary>
    [Collection(ColeccionAppWeb.Nombre)]
    public class AccessDeniedHttpTests
    {
        private readonly AppWebFixture _app;

        public AccessDeniedHttpTests(AppWebFixture app) => _app = app;

        [Fact]
        public async Task SinPermiso_SeVeLaPaginaDeAccesoDenegado()
        {
            using HttpClient cliente = await _app.CrearClienteConSesionAsync(AppWebFixture.SinPermisos);

            HttpResponseMessage redireccion = await cliente.GetAsync("/Suppliers");
            Assert.Equal(HttpStatusCode.Redirect, redireccion.StatusCode);
            Uri destino = redireccion.Headers.Location!;

            HttpResponseMessage pagina = await cliente.GetAsync(destino);
            string html = await pagina.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.Forbidden, pagina.StatusCode);
            Assert.Contains("No tienes permiso para ver esta página", html);
            Assert.Contains("no-store", pagina.Headers.CacheControl?.ToString());
        }

        [Fact]
        public async Task SinSesion_TambienResponde_SinErrores()
        {
            using HttpClient cliente = _app.CrearCliente();

            HttpResponseMessage pagina = await cliente.GetAsync("/Error/403?ReturnUrl=%2FSuppliers");

            Assert.Equal(HttpStatusCode.Forbidden, pagina.StatusCode);
            Assert.Contains("No tienes permiso para ver esta página", await pagina.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task ReturnUrl_NoSeUsaParaRedirigir()
        {
            using HttpClient cliente = await _app.CrearClienteConSesionAsync(AppWebFixture.SinPermisos);

            HttpResponseMessage pagina = await cliente.GetAsync("/Error/403?ReturnUrl=https%3A%2F%2Fejemplo.com");
            string html = await pagina.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.Forbidden, pagina.StatusCode);
            Assert.DoesNotContain("ejemplo.com", html);
        }
    }
}
