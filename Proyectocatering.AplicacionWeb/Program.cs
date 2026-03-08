using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.BLL.Implementacion;
using Proyectocatering.BLL.Interfaces;
using Proyectocatering.BLL.Services;
using Proyectocatering.BLL.Servicios;
using Proyectocatering.DAL.DBCONTEXT;
using System.Globalization;
using DinkToPdf;
using DinkToPdf.Contracts;
using System.Reflection;
using System.Runtime.Loader;
using Proyectocatering.AplicacionWeb.Utils;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// DB CONTEXT
builder.Services.AddDbContext<CateringMgContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("CadenaSQL"));
});

// Servicios de la capa BLL
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IRolService, RolService>();
builder.Services.AddScoped<IEmpleadoService, EmpleadoService>();
builder.Services.AddScoped<IBitacoraService, BitacoraService>();

// Tamaño máximo para archivos
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 5242880; // 5MB
});

// AUTENTICACIÓN
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();


// =====================================================
// ==               CONFIGURAR DINKTOPDF             ==
// =====================================================
var dllPath = Path.Combine(Directory.GetCurrentDirectory(), "DinkToPdf", "64bit", "libwkhtmltox.dll");

// Validación por seguridad
if (!System.IO.File.Exists(dllPath))
{
    throw new Exception("No se encontró la DLL de wkhtmltox en: " + dllPath);
}

// Cargar la librería nativa
var context = new CustomAssemblyLoadContext();
context.LoadUnmanagedLibrary(dllPath);

// Registrar servicio del convertidor PDF
builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));


// =====================================================

var app = builder.Build();

// Middlewares
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Ruta por defecto
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

// CULTURA
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

app.Run();


// =====================================================
// ==       CLASE PARA CARGAR DLL EXTERNA WKHTMLTOX   ==
// =====================================================

public class CustomAssemblyLoadContext : AssemblyLoadContext
{   
    public IntPtr LoadUnmanagedLibrary(string absolutePath)
    {
        return LoadUnmanagedDll(absolutePath);
    }

    protected override IntPtr LoadUnmanagedDll(string unmanagedDllPath)
    {
        return LoadUnmanagedDllFromPath(unmanagedDllPath);
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        return null;
    }
}
