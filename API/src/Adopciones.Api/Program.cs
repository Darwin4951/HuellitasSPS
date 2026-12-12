using System.Text.Json.Serialization;
using Adopciones.Api.Middleware;
using Adopciones.Api.Services;
using Adopciones.Application;
using Adopciones.Infrastructure;
using Microsoft.AspNetCore.Http.Features;
using Scalar.AspNetCore;

// Punto de entrada de la API de Huellitas SPS.
// 1) Configura el servidor, 2) registra los servicios de cada capa y
// 3) arma el orden en que se procesa cada solicitud HTTP.

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 1. Servidor web (Kestrel)
// ---------------------------------------------------------------------------
// Escucha en todas las interfaces para que el emulador Android llegue por 10.0.2.2.
const long TamanoMaximoSolicitud = 35L * 1024 * 1024; // 35 MB: cubre el video de 30 MB.

builder.WebHost.UseUrls("http://0.0.0.0:5000");
builder.WebHost.ConfigureKestrel(opciones =>
    opciones.Limits.MaxRequestBodySize = TamanoMaximoSolicitud);

builder.Services.Configure<FormOptions>(opciones =>
{
    opciones.MultipartBodyLengthLimit = TamanoMaximoSolicitud;
    opciones.MemoryBufferThreshold = 1024 * 1024;
});

// ---------------------------------------------------------------------------
// 2. Conexión a SQL Server
// ---------------------------------------------------------------------------
// La cadena "ConnectionStrings:Default" NO está en appsettings.json ni en GitHub.
// Se lee de User Secrets (la guarda 1-ConfigurarBD.bat) o de la variable de
// entorno ConnectionStrings__Default.
builder.Configuration.AddUserSecrets<Program>(optional: true);

var connectionString = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Falta la cadena de conexión ConnectionStrings:Default. Ejecuta 1-ConfigurarBD.bat " +
        "o usa: dotnet user-secrets set \"ConnectionStrings:Default\" \"<cadena>\" --project src/Adopciones.Api");
}

// Carpeta wwwroot donde se guardan las fotos y videos de las mascotas.
var webRoot = builder.Environment.WebRootPath;
if (string.IsNullOrWhiteSpace(webRoot))
{
    webRoot = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
}

// ---------------------------------------------------------------------------
// 3. Servicios de cada capa
// ---------------------------------------------------------------------------
builder.Services.AddApplication();                           // Casos de uso (servicios).
builder.Services.AddInfrastructure(connectionString, webRoot); // EF Core, repositorios, archivos.
builder.Services.AddScoped<IUrlResolver, RequestUrlResolver>(); // URLs públicas de foto/video.

builder.Services.AddControllers()
    .AddJsonOptions(opciones =>
    {
        opciones.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        opciones.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddOpenApi();

// CORS abierto: la API la consumen la app Android y el navegador en desarrollo.
builder.Services.AddCors(opciones =>
    opciones.AddDefaultPolicy(politica =>
        politica.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// ---------------------------------------------------------------------------
// 4. Pipeline HTTP (el orden importa)
// ---------------------------------------------------------------------------
var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>(); // Convierte errores en ProblemDetails.
app.UseCors();                                    // Antes de los archivos estáticos.
app.UseStaticFiles();                             // Sirve /uploads/... desde wwwroot.

app.MapControllers();
app.MapOpenApi();                                 // /openapi/v1.json
app.MapScalarApiReference(opciones =>             // /scalar/v1
    opciones.WithTitle("Huellitas SPS - API"));

app.Run();
