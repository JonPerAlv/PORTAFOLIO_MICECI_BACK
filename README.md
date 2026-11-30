# MICECI — Enterprise Backend API (.NET 10)

[![CI](https://github.com/JonPerAlv/PORTAFOLIO_MICECI_BACK/actions/workflows/ci.yml/badge.svg)](https://github.com/JonPerAlv/PORTAFOLIO_MICECI_BACK/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core%20%2B%20SPs-CC2927?logo=microsoftsqlserver&logoColor=white)
![License](https://img.shields.io/badge/Edition-Sanitized%20Portfolio-2ea44f)

Enterprise REST API built with **.NET 10 (ASP.NET Core)** using a clean N-Layer architecture. Designed to power a nationwide operational supervision, safety compliance, emergency drills, GIS monitoring, and executive reporting platform.

> **Portfolio Note:** This repository is a **sanitized public snapshot** of a production enterprise system, published to showcase architecture, security patterns, and code quality. Commit history is intentionally squashed, and all production secrets, connection strings, and institutional endpoints were removed and replaced with templates (`MIG.API/appsettings.example.json`).

---

## Architecture Overview

```mermaid
flowchart LR
    Client["Angular 19 SPA<br/>(PORTAFOLIO_MICECI_FRONT)"] -->|HTTPS + JWT| API["MIG.API<br/>Controllers, Middlewares,<br/>Swagger, HealthChecks"]
    API --> BLL["MIG.BLL<br/>Business Logic & Services"]
    API -.-> IOC["MIG.IOC<br/>Dependency Injection"]
    BLL --> DAL["MIG.DAL<br/>EF Core + Dynamic SPs"]
    DAL --> DB[("Microsoft SQL Server")]
    API --> Util["MIG.Utility<br/>JWT, Token Renewal,<br/>XSS Sanitizer, 2FA"]
    BLL --> DTO["MIG.DTO<br/>Contracts"]
    DAL --> Model["MIG.Model<br/>Domain Entities & DbContext"]
```

### Solution Structure (`MIG.sln`)

```text
miceci-backend/
├── MIG.API/        # Presentation layer: REST Controllers, Middlewares, Swagger, HealthChecks, Serilog
├── MIG.BLL/        # Business logic and application services
├── MIG.DAL/        # Data access: Entity Framework Core, SQL Server, generic & dynamic repositories
├── MIG.DTO/        # Data Transfer Objects (request/response contracts)
├── MIG.Model/      # Domain entities and database context
├── MIG.IOC/        # Dependency Injection (Inversion of Control) registration
├── MIG.Utility/    # Cross-cutting utilities: JWT, XSS/input sanitization, token renewal, helpers
└── MIG.Test/       # Automated unit test suite
```

---

## Key Technical Highlights

- **Security & Authentication:** JWT Bearer authentication, sliding/automatic token renewal via custom middleware (`TokenRenewalMiddleware`), email-based 2FA (SMTP), CAPTCHA validation, and input/XSS sanitization (`SanitizeInputFilter`, `SanitizerHelper`).
- **Observability & Resilience:** Structured JSON logging with **Serilog** (rolling files) and built-in **Health Checks** for SQL Server.
- **Hybrid Data Access:** Entity Framework Core for transactional operations combined with validated Stored Procedure execution for high-performance dynamic reporting.
- **Interactive API Docs:** OpenAPI / Swagger UI (`Swashbuckle.AspNetCore`).
- **Container & CI Ready:** Multi-stage `Dockerfile` and automated GitHub Actions build & test pipeline.

---

## Related Repositories

- **Frontend (Angular 19 + GIS):** [PORTAFOLIO_MICECI_FRONT](https://github.com/JonPerAlv/PORTAFOLIO_MICECI_FRONT)
- **GitHub Profile & Full Portfolio:** [JonPerAlv](https://github.com/JonPerAlv)

---

## Local Setup

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Microsoft SQL Server (local or remote)

### Steps
1. Copy the example configuration file:
   ```bash
   cp MIG.API/appsettings.example.json MIG.API/appsettings.json
   ```
2. Update `MIG.API/appsettings.json` with your local values:
   - `ConnectionStrings:DefaultConnection` (SQL Server connection string)
   - `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`
   - `AllowedOrigins` (e.g. `http://localhost:4200`)
   - `SmtpSettings` (optional, for email/2FA)
3. Restore, build, test, and run:
   ```bash
   dotnet restore MIG.sln
   dotnet test MIG.sln
   dotnet run --project MIG.API/MIG.API.csproj
   ```
4. Open Swagger UI at `http://localhost:5156/swagger`.

### Run with Docker
```bash
docker build -t miceci-backend .
docker run -p 8080:8080 -e ConnectionStrings__DefaultConnection="YOUR_SQL_CONNECTION" miceci-backend
```

---

## Author

**Jonathan Peralta** — Senior Full-Stack .NET & Angular Engineer | Technical Project Lead  
[LinkedIn](https://www.linkedin.com/in/jonperalv) · [GitHub](https://github.com/JonPerAlv)
