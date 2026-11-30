# MICECI — Backend API (.NET 10)

API REST empresarial construida en **.NET 10 (ASP.NET Core)** con arquitectura por capas, orientada a dar soporte a módulos de gestión operativa, catálogos, tableros ejecutivos, reportes dinámicos, notificaciones y administración de seguridad.

> **Nota de portafolio:** Esta es una versión pública y sanitizada creada con fines demostrativos de arquitectura y código. Los archivos de configuración productivos (`appsettings.json`), cadenas de conexión y credenciales fueron excluidos y sustituidos por una plantilla (`appsettings.example.json`).

## Arquitectura de la Solución (`MIG.sln`)

```text
miceci-backend/
├── MIG.API/        # Capa de presentación: Controllers REST, Middlewares, Swagger, HealthChecks, Serilog
├── MIG.BLL/        # Capa de lógica de negocio y servicios de aplicación
├── MIG.DAL/        # Capa de acceso a datos: Entity Framework Core, SQL Server y repositorios genéricos/dinámicos
├── MIG.DTO/        # Data Transfer Objects (contratos de entrada/salida)
├── MIG.Model/      # Entidades de dominio y contexto de base de datos
├── MIG.IOC/        # Contenedor de inyección de dependencias (Inversion of Control)
├── MIG.Utility/    # Utilidades transversales: JWT, sanitización XSS/inputs, renovación de tokens, helpers
└── MIG.Test/       # Proyecto de pruebas
```

## Características Técnicas Destacadas

- **Autenticación y Seguridad:** JWT Bearer Authentication, renovación automática de tokens vía middleware (`TokenRenewalMiddleware`), soporte para 2FA por SMTP, CAPTCHA y filtrado/sanitización de entradas (`SanitizeInputFilter`, `SanitizerHelper`).
- **Observabilidad y Resiliencia:** Logging estructurado con **Serilog** (archivos rotativos JSON) y **Health Checks** integrados para SQL Server.
- **Acceso a Datos Híbrido:** Entity Framework Core combinado con ejecución controlada y validada de procedimientos almacenados para reportes dinámicos.
- **Documentación Interactiva:** Swagger / OpenAPI (`Swashbuckle.AspNetCore`).

## Requisitos Previos

- .NET 10 SDK
- SQL Server (local o remoto)
- Frontend Angular ([`PORTAFOLIO_MICECI_FRONT`](https://github.com/JonPerAlv/PORTAFOLIO_MICECI_FRONT))

## Configuración y Ejecución Local

1. Copiar el archivo de configuración de ejemplo:
   ```bash
   cp MIG.API/appsettings.example.json MIG.API/appsettings.json
   ```

2. Editar `MIG.API/appsettings.json` con tus propios valores locales:
   - `ConnectionStrings:DefaultConnection` (cadena de conexión a SQL Server)
   - `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`
   - `AllowedOrigins` (ej. `http://localhost:4200`)
   - `SmtpSettings` (opcional, para envío de correos/2FA)

3. Restaurar paquetes y ejecutar el API:
   ```bash
   dotnet restore MIG.sln
   dotnet run --project MIG.API/MIG.API.csproj
   ```

4. Abrir Swagger UI en `http://localhost:5156/swagger`.
