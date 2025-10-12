🧅 .NET 8 + Onion Architecture REST API

A clean, testable, and production-ready .NET 8 Web API built with Onion Architecture, EF Core + PostgreSQL, JWT authentication, role-based authorization (RBAC), DTOs (manually mapped), and first-class Swagger/OpenAPI docs.
This repository contains the backend only (the React client lives in a separate repo).

✨ Highlights

🧅 Onion Architecture (Domain → Application → Infrastructure → API) for maintainability and clear boundaries

🐘 PostgreSQL with EF Core (Code-First, migrations)

🧩 DTO layer with manual mapping for full control over transformations

🔐 JWT auth with role-based authorization (e.g., Admin, User)

📜 Swagger/OpenAPI for interactive documentation

🧪 Endpoints validated with Postman

🔌 Designed to integrate seamlessly with a React + Axios frontend (separate repository)

🧭 Architecture at a Glance

Domain: Entities, core rules, and contracts that model the business

Application: Use cases, services, DTOs, validation, mapping

Infrastructure: EF Core context, repository implementations, data access

API: Controllers, authentication, dependency injection, middleware, Swagger

Why Onion? Inward dependencies keep business logic independent from frameworks and databases, enabling easier testing, safer refactors, and cleaner growth over time.

🧰 Tech Stack

.NET 8 (ASP.NET Core Web API)

EF Core (Code-First) + PostgreSQL

JWT Bearer authentication + RBAC

Swagger / OpenAPI documentation

Postman collections for manual verification (where applicable)

⚙️ Configuration (Overview)

Set these values in your environment or configuration files before running:

Database: connection string for PostgreSQL

JWT: issuer, audience, secret key, token lifetime

CORS: allowed origins for your frontend

Logging: desired log levels and sinks

Tip: Keep secrets out of version control by using environment variables or a secure secret store.

🚀 Running Locally (High Level)

Ensure .NET 8 SDK and PostgreSQL are installed and reachable.

Restore dependencies and build the solution.

Apply database migrations to provision the schema.

Start the API from your IDE or CLI.

Open the Swagger UI to explore and test the API interactively.

The API is designed to work out-of-the-box with a React client using Axios for requests and automatic Authorization headers once a JWT is issued.

🛡️ Security & Roles

Authentication uses JWT Bearer tokens.

Authorization leverages role claims (e.g., Admin, User) for protected operations.

Controllers enforce access with role attributes so only authorized users can perform sensitive actions.

📦 DTO & Mapping Strategy

DTOs encapsulate input/output across API boundaries.

Manual mapping is used intentionally for explicit, readable transformations and minimal dependencies.

Validation resides in the Application layer to keep controllers thin and business logic consistent.

🔍 API Documentation

Swagger/OpenAPI is included for discoverability and quick verification.

Use the “Authorize” button in Swagger to test secured routes with a JWT.

🧑‍💻 Frontend Integration

The API is consumed by a React application via Axios (separate repository).

CORS is configured to allow the client domain(s).

The client attaches the JWT in the Authorization header for protected requests.
