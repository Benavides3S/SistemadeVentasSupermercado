using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SistemadeVentasSupermercado.Web.Controllers
{
    public class ErrorController : Controller
    {
        // A esta página llega quien intenta abrir algo sin permiso: [CustomAuthorize] devuelve "Forbid"
        // y la cookie de sesión redirige aquí (AccessDeniedPath en CustomConfiguration).
        // Es anónima para que nunca falle, pero no muestra datos: solo el aviso y enlaces fijos.
        // El parámetro ReturnUrl que agrega la redirección se ignora a propósito (no se usa para redirigir).
        [AllowAnonymous]
        [HttpGet("/Error/403")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult AccessDenied()
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View();
        }
    }
}
