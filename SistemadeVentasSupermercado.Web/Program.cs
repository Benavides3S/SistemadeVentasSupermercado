
using SistemadeVentasSupermercado.Web;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
// Los números se envían y leen con punto decimal (1.5).
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    // Con la pantalla bloqueada no se ejecuta ninguna acción (corre antes que los demás filtros).
    options.Filters.Add<SistemadeVentasSupermercado.Web.Core.ScreenLock.ScreenLockFilter>();
    // Con contraseña temporal, toda página lleva a "Cambiar contraseña".
    options.Filters.Add<SistemadeVentasSupermercado.Web.Core.Filters.MustChangePasswordFilter>();
});

builder.AddCustomConfiguration();

WebApplication app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    // Excepciones: página propia sin detalles técnicos (en Development se ve la página de diagnóstico).
    app.UseExceptionHandler("/Error/500");
    app.UseHsts();
}

// Respuestas 4xx/5xx sin contenido (dirección inexistente, NotFound(), formulario caducado...): página propia.
// Las que ya traen contenido (JSON, archivos) no se tocan. Ver ErrorController.
app.UseStatusCodePagesWithReExecute("/Error/{0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthentication();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.AddCustomWebApplicationConfiguration();

app.Run();

// Necesario para que las pruebas (WebApplicationFactory) puedan arrancar la aplicación.
public partial class Program { }
