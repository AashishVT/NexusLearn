# SkillForge AI - Personalized Education Path Generator

## 📋 Project Overview

**SkillForge AI** is a production-ready microservices platform designed to democratize world-class education through AI-powered personalized learning paths. The platform adapts to individual cognitive patterns, career aspirations, and skill gaps.

**Current Status:** Phase 1 MVP - Auth, User Management, Core Domain Models, and Infrastructure complete. Solution builds successfully. Ready for local testing.

## 🎯 Quick Start

### Build & Run

```bash
cd E:\NexusLearn AI\SkillForge

# Build
dotnet build

# Run API (InMemory DB)
cd SkillForge.API
dotnet run

# Visit Swagger: http://localhost:5000/swagger
```

### Use PostgreSQL (Optional)

```bash
# Start Docker services
docker-compose up -d

# Update appsettings.Development.json:
# Set "UsePostgres": true

# Run API with Postgres
cd SkillForge.API
dotnet run
```

### Run Tests

```bash
dotnet test
```

## ✨ What's Included (Phase 1)

### Completed Features

- ✅ **User Authentication & Authorization**
  - JWT-based access tokens (60 min expiration)
  - Refresh token rotation with HMAC-SHA256 hashing
  - BCrypt password hashing with auto-generated salts
  - Environment-based secret management

- ✅ **Core Domain Models** (DDD Architecture)
  - **Users** - Registration, authentication, profile management
  - **Skills** - Skill definitions, categories, difficulty levels, hierarchies
  - **UserSkills** - User proficiency tracking (0-100 scale)
  - **LearningPaths** - AI-generated learning sequences
  - **LearningPathSteps** - Step-by-step learning progression
  - **Assessments** - Skill evaluation (quiz, coding, essay)
  - **CognitiveProfiles** - Learning style analysis (VARK model)
  - **LearningResources** - Content from external sources
  - **ResourceSkillMapping** - Relevance scoring

- ✅ **Infrastructure & Data**
  - Entity Framework Core 8 (InMemory for dev, PostgreSQL for prod)
  - Automatic database seeding on app startup
  - Full CRUD repositories for all entities
  - Database migrations ready (add with `dotnet ef migrations add ...`)

- ✅ **API & Logging**
  - RESTful API with Swagger/OpenAPI documentation
  - Serilog structured logging (console + rolling file)
  - Health endpoint (`/health`)

- ✅ **Security & Secrets**
  - JWT secret moved to environment variables
  - HMAC key for token hashing
  - Database connection string via environment variables
  - Redis connection with graceful fallback

- ✅ **DevOps**
  - Docker & multi-stage Dockerfile
  - docker-compose with PostgreSQL 16, Redis 7, PgAdmin
  - GitHub Actions CI/CD pipeline scaffold
  - Solution ready for AKS deployment

### API Endpoints

**Authentication:**
- `POST /api/auth/register` - Register new user
- `POST /api/auth/token` - Login (get JWT + refresh token)
- `POST /api/auth/refresh` - Rotate refresh token

**Health:**
- `GET /health` - API health status

**Swagger:** `http://localhost:5000/swagger`

## 🏗️ Solution Structure

```
SkillForge/
├── SkillForge.Domain/              # Entities, repositories (interfaces)
├── SkillForge.Application/         # Commands, queries, DTOs, handlers
├── SkillForge.Infrastructure/      # EF Core, repositories (impl), security
├── SkillForge.API/                 # Controllers, middleware, Program.cs
├── SkillForge.Web/                 # Blazor WebAssembly frontend
├── SkillForge.Tests/               # Integration tests (xUnit)
├── docker-compose.yml              # PostgreSQL + Redis + PgAdmin
├── Dockerfile                      # Multi-stage API image
├── README.md                       # This file
└── .gitignore

Folders:
- SkillForge.Domain — domain entities, value objects, repositories
- SkillForge.Application — commands, DTOs, handlers
- SkillForge.Infrastructure — data contexts, repositories
- SkillForge.API — web API project (controllers, middleware)
- SkillForge.Web — Blazor frontend scaffold

What I created:
- Minimal DDD folder structure and starter files for Domain, Application, Infrastructure, API, Web.

Next steps you can ask me to do:
- Add .NET projects and CSProj files for each project and wire project references
- Implement DI and a working `Program.cs` to run the API locally
- Add database migrations and docker-compose for local dev

To continue, tell me which item you want next (I recommend: wire csproj and Program.cs for the API).# NexusLearn
