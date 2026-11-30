using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SistemadeVentasSupermercado.Web.Models;

namespace SistemadeVentasSupermercado.Web.Controllers
{
    /// <summary>
    /// Páginas de error propias, en español y sin detalles técnicos.
    ///  - /Error/403: aquí redirige la cookie cuando [CustomAuthorize] niega (AccessDeniedPath).
    ///  - /Error/{código}: UseStatusCodePagesWithReExecute la muestra cuando una respuesta 4xx/5xx sale vacía
    ///    (dirección inexistente, NotFound(), token antiforgery inválido...).
    ///  - /Error/500: UseExceptionHandler la muestra cuando hay una excepción (fuera de Development).
    /// Es anónima para que nunca falle y no muestra datos del negocio. Acepta cualquier método porque la
    /// re-ejecución conserva el del pedido original (un POST que falló vuelve a entrar como POST), y por eso
    /// tampoco valida el token antiforgery (si no, un formulario caducado fallaría otra vez aquí).
    /// El parámetro ReturnUrl que agrega la redirección de 403 se ignora a propósito (no se usa para redirigir).
    /// </summary>
    [IgnoreAntiforgeryToken]
    public class ErrorController : Controller
    {
        private readonly ILogger<ErrorController> _logger;

        public ErrorController(ILogger<ErrorController> logger) => _logger = logger;

        [AllowAnonymous]
        [Route("/Error/{code:int}")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Status(int code)
        {
            if (code < 400 || code > 599) code = StatusCodes.Status404NotFound;

            // 423 es la pantalla bloqueada: el JavaScript solo mira el código, sin página.
            // Tampoco se arma una página para lo que no la pidió (imágenes, fetch que esperan JSON).
            if (code == StatusCodes.Status423Locked || !AcceptsHtml())
                return StatusCode(code);

            Response.StatusCode = code;
            string? reference = code >= 500 ? LogServerError() : null;
            return View("Status", ErrorPageViewModel.For(code, reference));
        }

        // Código corto que el usuario puede dictar; queda en el registro junto con la ruta y la excepción,
        // para que el administrador encuentre el error. La página nunca muestra el detalle técnico.
        private string LogServerError()
        {
            string traceId = Activity.Current?.TraceId.ToString() ?? HttpContext.TraceIdentifier;
            string reference = new string(traceId.Where(char.IsLetterOrDigit).Take(8).ToArray()).ToUpperInvariant();

            IExceptionHandlerPathFeature? error = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            if (error is not null)
                _logger.LogError(error.Error, "Error del servidor con referencia {Referencia} en {Ruta}.", reference, error.Path);
            else
                _logger.LogError("Error del servidor con referencia {Referencia} en {Ruta}.", reference, HttpContext.Request.Path);

            return reference;
        }

        // Los navegadores piden páginas con "text/html"; fetch() manda "*/*" y las imágenes "image/...".
        private bool AcceptsHtml() =>
            Request.Headers.Accept.ToString().Contains("text/html", StringComparison.OrdinalIgnoreCase);
    }
}
