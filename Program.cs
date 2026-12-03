using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using EcosistemaAcademico.Models;
using EcosistemaAcademico.Models.Data;
using EcosistemaAcademico.Models.Entidades;
using EcosistemaAcademico.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;

var builder = WebApplication.CreateBuilder(args);

// Cultura dominicana: fechas dd/MM/yyyy y punto como separador decimal
var cultura = new CultureInfo("es-DO");
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

builder.Services.AddControllersWithViews(options =>
{
    // Todos los POST exigen el token antifalsificación
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

    // Mensajes de error de conversión en español (ej. escribir letras en un campo numérico)
    var m = options.ModelBindingMessageProvider;
    m.SetValueMustBeANumberAccessor(campo => $"El campo {campo} debe ser un número.");
    m.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"\"{valor}\" no es un valor válido para {campo}.");
    m.SetValueIsInvalidAccessor(valor => $"\"{valor}\" no es un valor válido.");
    m.SetValueMustNotBeNullAccessor(_ => "Este campo es obligatorio.");
    m.SetMissingBindRequiredValueAccessor(campo => $"Falta el valor de {campo}.");
    m.SetMissingKeyOrValueAccessor(() => "Falta un valor obligatorio.");
    m.SetMissingRequestBodyRequiredValueAccessor(() => "La solicitud no tiene datos.");
    m.SetNonPropertyAttemptedValueIsInvalidAccessor(valor => $"\"{valor}\" no es un valor válido.");
    m.SetNonPropertyUnknownValueIsInvalidAccessor(() => "El valor no es válido.");
    m.SetNonPropertyValueMustBeANumberAccessor(() => "El valor debe ser un número.");
    m.SetUnknownValueIsInvalidAccessor(campo => $"El valor de {campo} no es válido.");

    // Los campos de texto opcionales no deben marcarse como obligatorios por ser "string"
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

// Las tildes y la ñ se escriben tal cual en el HTML (sin convertirlas a &#xE1;)
builder.Services.Configure<WebEncoderOptions>(o =>
    o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddMemoryCache();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ControlIntentosLogin>();
builder.Services.AddScoped<EmparejamientoService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Account/Login";
        o.LogoutPath = "/Account/Logout";
        o.AccessDeniedPath = "/Account/AccesoDenegado";
        o.ExpireTimeSpan = TimeSpan.FromHours(2);
        o.SlidingExpiration = true;
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Lax;

        // Si un administrador desactiva o elimina a un usuario, su sesión deja de valer
        o.Events.OnValidatePrincipal = async ctx =>
        {
            var id = ctx.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var db = ctx.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            if (!int.TryParse(id, out var uid) || !await db.Usuarios.AnyAsync(u => u.Id == uid && u.Estado))
            {
                ctx.RejectPrincipal();
                await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

var app = builder.Build();

// Crea o actualiza la base de datos en SQL Server y carga los datos iniciales
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        db.Database.Migrate();
    }
    catch (Exception ex)
    {
        app.Logger.LogCritical(ex,
            "No se pudo crear o actualizar la base de datos en SQL Server. Revisa que SQL Server esté encendido " +
            "y que la cadena 'DefaultConnection' de appsettings.json apunte a tu servidor. Si la base es de pruebas " +
            "de una versión anterior, puedes borrarla con 'dotnet ef database drop' y volver a ejecutar la aplicación.");
        throw;
    }

    if (!db.Administradores.Any())
    {
        var cfg = app.Configuration.GetSection("AdminInicial");
        db.Administradores.Add(new Administrador
        {
            Nombre = "Admin",
            Apellido = "Sistema",
            Correo = cfg["Correo"] ?? "admin@ecosistema.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(cfg["Password"] ?? "Admin123*"),
            Rol = Roles.Administrador,
            Departamento = "Tecnología",
            NivelAcceso = "Total",
            Cargo = "Administrador general"
        });
        db.SaveChanges();
    }

    // Datos de ejemplo para la demostración (solo en desarrollo)
    if (app.Environment.IsDevelopment())
        DatosDemo.Sembrar(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/Estado", "?codigo={0}");

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultura),
    SupportedCultures = new[] { cultura },
    SupportedUICultures = new[] { cultura },
    RequestCultureProviders = new List<IRequestCultureProvider>()
});

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
