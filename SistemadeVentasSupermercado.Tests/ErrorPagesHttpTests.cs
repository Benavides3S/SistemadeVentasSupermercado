using System.Net;
using SistemadeVentasSupermercado.Tests.Infraestructura;

namespace SistemadeVentasSupermercado.Tests
{
    /// <summary>
    /// Páginas de error propias (ErrorController + Views/Error/Status.cshtml).
    /// El navegador pide páginas con "Accept: text/html"; fetch() e imágenes no, y a esos se les responde
    /// solo con el código (el JavaScript lo revisa).
    /// </summary>
    [Collection(ColeccionAppWeb.Nombre)]
    public class ErrorPagesHttpTests
    {
        private readonly AppWebFixture _app;

        public ErrorPagesHttpTests(AppWebFixture app) => _app = app;

        private static async Task<HttpResponseMessage> PedirPaginaAsync(HttpClient cliente, HttpMethod metodo, string ruta, HttpContent? contenido = null)
        {
            using HttpRequestMessage peticion = new(metodo, ruta) { Content = contenido };
            peticion.Headers.Add("Accept", "text/html,application/xhtml+xml");
            return await cliente.SendAsync(peticion);
        }

        // Razor escribe las tildes como entidades (&#xE1;): se decodifican para buscar el texto.
        private static async Task<string> TextoAsync(HttpResponseMessage respuesta) =>
            WebUtility.HtmlDecode(await respuesta.Content.ReadAsStringAsync());

        // ---------- 403: sin permiso ----------

        [Fact]
        public async Task SinPermiso_SeVeLaPaginaDeAccesoDenegado()
        {
            using HttpClient cliente = await _app.CrearClienteConSesionAsync(AppWebFixture.SinPermisos);

            HttpResponseMessage redireccion = await PedirPaginaAsync(cliente, HttpMethod.Get, "/Suppliers");
            Assert.Equal(HttpStatusCode.Redirect, redireccion.StatusCode);

            HttpResponseMessage pagina = await PedirPaginaAsync(cliente, HttpMethod.Get, redireccion.Headers.Location!.ToString());
            string html = await TextoAsync(pagina);

            Assert.Equal(HttpStatusCode.Forbidden, pagina.StatusCode);
            Assert.Contains("No tienes permiso para ver esta página", html);
            Assert.Contains("no-store", pagina.Headers.CacheControl?.ToString());
        }

        [Fact]
        public async Task AccesoDenegado_SinSesion_TambienResponde()
        {
            using HttpClient cliente = _app.CrearCliente();

            HttpResponseMessage pagina = await PedirPaginaAsync(cliente, HttpMethod.Get, "/Error/403?ReturnUrl=%2FSuppliers");

            Assert.Equal(HttpStatusCode.Forbidden, pagina.StatusCode);
            Assert.Contains("No tienes permiso para ver esta página", await TextoAsync(pagina));
        }

        [Fact]
        public async Task AccesoDenegado_NoUsaReturnUrlParaRedirigir()
        {
            using HttpClient cliente = await _app.CrearClienteConSesionAsync(AppWebFixture.SinPermisos);

            HttpResponseMessage pagina = await PedirPaginaAsync(cliente, HttpMethod.Get, "/Error/403?ReturnUrl=https%3A%2F%2Fejemplo.com");

            Assert.Equal(HttpStatusCode.Forbidden, pagina.StatusCode);
            Assert.DoesNotContain("ejemplo.com", await TextoAsync(pagina));
        }

        // ---------- 404: no existe ----------

        [Fact]
        public async Task DireccionInexistente_MuestraPaginaNoEncontrada_ConMenu()
        {
            using HttpClient cliente = await _app.CrearClienteConSesionAsync(AppWebFixture.Supervisor);

            HttpResponseMessage pagina = await PedirPaginaAsync(cliente, HttpMethod.Get, "/EstaPaginaNoExiste/Nunca");
            string html = await TextoAsync(pagina);

            Assert.Equal(HttpStatusCode.NotFound, pagina.StatusCode);
            Assert.Contains("No encontramos esta página", html);
            Assert.Contains("sv-menu", html);
        }

        [Fact]
        public async Task NoEncontrado_ParaFetch_SoloDevuelveElCodigo()
        {
            using HttpClient cliente = await _app.CrearClienteConSesionAsync(AppWebFixture.Supervisor);

            HttpResponseMessage respuesta = await cliente.GetAsync("/EstaPaginaNoExiste/Nunca");

            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
            Assert.Equal(string.Empty, await respuesta.Content.ReadAsStringAsync());
        }

        // ---------- 400: formulario caducado (token antiforgery inválido) ----------

        [Fact]
        public async Task FormularioSinToken_MuestraPaginaCaducada()
        {
            using HttpClient cliente = _app.CrearCliente();

            HttpResponseMessage pagina = await PedirPaginaAsync(cliente, HttpMethod.Post, "/Account/Login",
                new FormUrlEncodedContent([new("Email", "nadie@ejemplo.com"), new("Password", "x")]));
            string html = await TextoAsync(pagina);

            Assert.Equal(HttpStatusCode.BadRequest, pagina.StatusCode);
            Assert.Contains("La página caducó", html);
            Assert.Contains("Recargar la página", html);
        }

        [Fact]
        public async Task FormularioSinToken_ParaFetch_SoloDevuelveElCodigo()
        {
            using HttpClient cliente = _app.CrearCliente();

            HttpResponseMessage respuesta = await cliente.PostAsync("/Account/Login",
                new FormUrlEncodedContent([new("Email", "nadie@ejemplo.com"), new("Password", "x")]));

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal(string.Empty, await respuesta.Content.ReadAsStringAsync());
        }

        // ---------- 500: error del servidor ----------

        [Fact]
        public async Task ErrorDelServidor_SinMenu_ConCodigoDeReferencia_SinDetalles()
        {
            using HttpClient cliente = await _app.CrearClienteConSesionAsync(AppWebFixture.Supervisor);

            HttpResponseMessage pagina = await PedirPaginaAsync(cliente, HttpMethod.Get, "/Error/500");
            string html = await TextoAsync(pagina);

            Assert.Equal(HttpStatusCode.InternalServerError, pagina.StatusCode);
            Assert.Contains("Algo salió mal", html);
            Assert.Contains("Código de referencia", html);
            // Layout mínimo: sin menú ni datos del usuario (pueden fallar si la base de datos es lo que falló).
            Assert.DoesNotContain("sv-menu", html);
            Assert.DoesNotContain("jhond", html);
        }

        // ---------- Códigos que no llevan página ----------

        [Fact]
        public async Task PantallaBloqueada423_NoSeConvierteEnPagina()
        {
            using HttpClient cliente = _app.CrearCliente();

            HttpResponseMessage respuesta = await PedirPaginaAsync(cliente, HttpMethod.Get, "/Error/423");

            Assert.Equal((HttpStatusCode)423, respuesta.StatusCode);
            Assert.Equal(string.Empty, await respuesta.Content.ReadAsStringAsync());
        }
    }
}
