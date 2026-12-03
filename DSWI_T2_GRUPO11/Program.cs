using DSWI_T2_GRUPO11.Data;
using Microsoft.EntityFrameworkCore;

// DSWI - EVALUACIÓN T2 - GRUPO 11
// Archivo: Program.cs

// 01. Inicialización de la aplicación
var builder = WebApplication.CreateBuilder(args);

// 02. Configuración de servicios MVC
builder.Services.AddControllersWithViews();

// 03. Configuración de Entity Framework Core
builder.Services.AddDbContext<AcademiaContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("AcademiaConnection")));

// 04. Construcción de la aplicación
var app = builder.Build();

// 05. Configuración del manejo de errores
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 06. Configuración de middleware
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

// 07. Configuración de recursos estáticos
app.MapStaticAssets();

// 08. Configuración de rutas MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// 09. Ejecución de la aplicación
app.Run();