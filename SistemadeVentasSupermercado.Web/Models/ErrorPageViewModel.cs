namespace SistemadeVentasSupermercado.Web.Models
{
    /// <summary>Datos de una página de error (Views/Error/Status.cshtml). Nunca lleva detalles técnicos.</summary>
    public class ErrorPageViewModel
    {
        public int StatusCode { get; init; }
        public required string Icon { get; init; }
        public required string Title { get; init; }
        public required string Message { get; init; }

        /// <summary>Código para que el administrador busque el error en el registro (solo en errores 5xx).</summary>
        public string? Reference { get; init; }

        /// <summary>Ofrece "Recargar la página" (formulario caducado).</summary>
        public bool ShowReload { get; init; }

        /// <summary>Página sin menú ni consultas a la base de datos (el error puede venir de la base).</summary>
        public bool Minimal => StatusCode >= 500;

        public static ErrorPageViewModel For(int statusCode, string? reference = null) => statusCode switch
        {
            400 => new()
            {
                StatusCode = 400,
                Icon = "bi-arrow-clockwise",
                Title = "La página caducó",
                Message = "El formulario estuvo abierto mucho tiempo o se envió desde otra pestaña. Revisa si lo que hacías quedó guardado y, si no, recarga la página y vuelve a intentarlo.",
                ShowReload = true
            },
            403 => new()
            {
                StatusCode = 403,
                Icon = "bi-shield-lock",
                Title = "No tienes permiso para ver esta página",
                Message = "Tu rol no incluye esta opción. Si la necesitas para tu trabajo, pídele a un administrador que te dé el permiso."
            },
            404 => new()
            {
                StatusCode = 404,
                Icon = "bi-signpost-split",
                Title = "No encontramos esta página",
                Message = "La dirección no existe o lo que buscas ya no está. Revisa la dirección o vuelve al inicio."
            },
            405 => new()
            {
                StatusCode = 405,
                Icon = "bi-sign-stop",
                Title = "Esta acción no se puede hacer así",
                Message = "La página se abrió de una forma que no está permitida. Vuelve atrás y usa los botones de la pantalla."
            },
            >= 500 => new()
            {
                StatusCode = statusCode,
                Icon = "bi-exclamation-octagon",
                Title = "Algo salió mal",
                Message = "No pudimos completar lo que pediste. Si estabas guardando algo, revisa si quedó registrado antes de repetirlo. Si el problema sigue, avisa al administrador y dale el código de referencia.",
                Reference = reference
            },
            _ => new()
            {
                StatusCode = statusCode,
                Icon = "bi-exclamation-circle",
                Title = "No se pudo mostrar la página",
                Message = "Ocurrió un problema con la solicitud. Vuelve atrás e inténtalo de nuevo."
            }
        };
    }
}
