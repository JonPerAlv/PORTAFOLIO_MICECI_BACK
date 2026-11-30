using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using MIG.IOC;
using Microsoft.OpenApi.Models;
using MIG.Utility;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configurar Serilog leyendo la sección en appsettings.json
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

// Configurar límite de tamaño de carga de archivos (50 MB)
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 52428800; // 50 MB
});
builder.WebHost.ConfigureKestrel(options =>
{
    // Hardening SOC 2 CC6.1 / ISO 27001 A.8.26: Ocultar banner de Kestrel
    options.AddServerHeader = false;
    options.Limits.MaxRequestBodySize = 52428800; // 50 MB
});

// -----------------------------------------------------------------------------
// Configuración inicial
// -----------------------------------------------------------------------------
ConnectionUtils.ConfigureConfiguration(builder.Configuration);

var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtKey = builder.Configuration["Jwt:Key"];

if (string.IsNullOrEmpty(jwtKey))
    throw new InvalidOperationException("JWT Key no configurada");
if (jwtKey.Length < 32)
    throw new InvalidOperationException("JWT Key minimo 32 caracteres");

// Inyección de dependencias (tu contenedor personalizado)
builder.Services.InyectarDependencias(builder.Configuration);

// -----------------------------------------------------------------------------
// CORS
// -----------------------------------------------------------------------------
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();
if (allowedOrigins == null || allowedOrigins.Length == 0)
    throw new InvalidOperationException("AllowedOrigins no configurado en appsettings.json");

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSubdomains", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .SetIsOriginAllowedToAllowWildcardSubdomains()
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials()               // <-- permite cookies / Authorization header
              .WithExposedHeaders("X-New-Token", "X-Token-Renewed", "X-Token-Expired", "Content-Disposition");
    });
});

// -----------------------------------------------------------------------------
// Autenticación JWT
// -----------------------------------------------------------------------------
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtIssuer,
                        ValidAudience = jwtIssuer,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                        ClockSkew = TimeSpan.FromMinutes(5)
                    };
                });

// -----------------------------------------------------------------------------
// MVC / Controllers
// -----------------------------------------------------------------------------
builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    options.Filters.Add<SanitizeInputFilter>();
});

// -----------------------------------------------------------------------------
// Swagger (OpenAPI)
// -----------------------------------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MIG API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// -----------------------------------------------------------------------------
// Health checks (SQL)
// -----------------------------------------------------------------------------
builder.Services.AddHealthChecks()
                .AddSqlServer(ConnectionUtils.ObtenerCadenaConexion());

// Optimización de compresión HTTP (Gzip/Brotli) para respuestas
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProvider>();
    options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProvider>();
});
builder.Services.Configure<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProviderOptions>(options =>
{
    options.Level = System.IO.Compression.CompressionLevel.Fastest;
});
builder.Services.Configure<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProviderOptions>(options =>
{
    options.Level = System.IO.Compression.CompressionLevel.Fastest;
});

var app = builder.Build();

// -----------------------------------------------------------------------------
// Middleware pipeline
// -----------------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "MIG API v1"));
}
else
{
    // Hardening SOC 2 CC7.1 / ISO 27001 A.8.28: Máscara de errores en producción y HSTS
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            context.Response.StatusCode = Microsoft.AspNetCore.Http.StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new MIG.Utility.Response<string>
            {
                status = false,
                msg = "Ha ocurrido un error interno en el servidor. La transacción ha sido cancelada por seguridad."
            });
        });
    });
    app.UseHsts();
}

// 0️⃣ Compresión y Cabeceras de seguridad HTTP
app.UseResponseCompression();
app.UseSecurityHeaders();

// 1️⃣ Routing – imprescindible antes de CORS
app.UseRouting();

// 2️⃣ Forwarded headers (cuando IIS termina SSL en 443)
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

// 3️⃣ CORS – se ejecuta **después** de UseRouting
app.UseCors("AllowSubdomains");

// 🔄 Renovación automática de tokens JWT (sesión deslizante)
app.UseTokenRenewal();

// 4️⃣ Autenticación / Autorización
app.UseAuthentication();
app.UseAuthorization();

// 5️⃣ Endpoints
app.MapHealthChecks("/health");
app.MapControllers();

app.Run();