using DSWI_T2_GRUPO11.Data;
using DSWI_T2_GRUPO11.Interfaces;
using DSWI_T2_GRUPO11.Services;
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

// 04. Inyección de dependencias
builder.Services.AddScoped<IStudentService, StudentService>();

// 05. Construcción de la aplicación
var app = builder.Build();

// 06. Configuración del manejo de errores
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 07. Configuración de middleware
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

// 08. Configuración de recursos estáticos
app.MapStaticAssets();

// 09. Configuración de rutas MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// 10. Ejecución de la aplicación
app.Run();