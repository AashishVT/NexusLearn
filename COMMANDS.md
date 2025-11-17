# SkillForge AI - Quick Command Reference

## 🚀 Essential Commands

### Build & Run

```bash
# Navigate to project
cd "E:\NexusLearn AI\SkillForge"

# Build (Debug)
dotnet build

# Build (Release - optimized)
dotnet build --configuration Release

# Run API (InMemory database)
dotnet run --project SkillForge.API

# Run API in Release mode
dotnet run --project SkillForge.API --configuration Release
```

### Testing

```bash
# Run all tests
dotnet test

# Run tests with verbosity
dotnet test --verbosity detailed

# Run specific test project
dotnet test SkillForge.Tests/SkillForge.Tests.csproj

# Run tests without rebuilding
dotnet test --no-build

# Run with code coverage
dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover
```

### Database

```bash
# Start Docker services (Postgres + Redis + PgAdmin)
docker-compose up -d

# Stop Docker services
docker-compose down

# View Docker logs
docker-compose logs -f

# Access Postgres
docker-compose exec db psql -U postgres -d skillforge

# View database in PgAdmin
# Visit: http://localhost:5050
# Login: admin@skillforge.local / admin

# Create migration
dotnet ef migrations add <MigrationName> -p SkillForge.Infrastructure -s SkillForge.API

# Apply migrations
dotnet ef database update -p SkillForge.Infrastructure -s SkillForge.API

# Remove last migration
dotnet ef migrations remove -p SkillForge.Infrastructure -s SkillForge.API
```

### Package Management

```bash
# Restore NuGet packages
dotnet restore

# Add NuGet package
dotnet add SkillForge.API package <PackageName>

# Remove NuGet package
dotnet remove SkillForge.API package <PackageName>

# Update all packages
dotnet package update

# List outdated packages
dotnet outdated
```

### Docker

```bash
# Build Docker image
docker build -f Dockerfile -t skillforge-api:latest .

# Run container
docker run -p 5000:8080 \
  -e SKILLFORGE_JWT_SECRET=dev_secret \
  -e SKILLFORGE_CONNECTION_STRING="Server=host.docker.internal;..." \
  skillforge-api:latest

# Tag image for registry
docker tag skillforge-api:latest myregistry.azurecr.io/skillforge-api:latest

# Push to registry
docker push myregistry.azurecr.io/skillforge-api:latest

# View image layers
docker image history skillforge-api:latest

# Remove image
docker rmi skillforge-api:latest
```

### Code Cleanup

```bash
# Format code
dotnet format

# Analyze code quality
dotnet analyze

# Run code analyzers
dotnet build /p:EnforceCodeStyleInBuild=true

# Clean build artifacts
dotnet clean

# Remove bin/obj directories
rm -r -Force "*/bin", "*/obj"
```

### Git Workflow

```bash
# Initialize git (if needed)
git init

# Stage changes
git add .

# Commit changes
git commit -m "feat: add OAuth2 support"

# Push to remote
git push origin main

# Create feature branch
git checkout -b feature/oauth2

# Merge feature branch
git merge feature/oauth2

# Tag release
git tag -a v1.0.0 -m "Release v1.0.0"
git push origin v1.0.0
```

### Environment Variables (Production)

```bash
# Set environment variables (PowerShell)
$env:SKILLFORGE_JWT_SECRET = "your-secret-key"
$env:SKILLFORGE_HMAC_KEY = "your-hmac-key"
$env:SKILLFORGE_CONNECTION_STRING = "Server=...;Password=...;"
$env:SKILLFORGE_REDIS_CONNECTION = "your-redis-host:6379"

# Verify environment variables
$env:SKILLFORGE_JWT_SECRET

# Set for current session only (bash)
export SKILLFORGE_JWT_SECRET="your-secret-key"
```

### Troubleshooting

```bash
# Check .NET version
dotnet --version

# List installed runtimes
dotnet --list-runtimes

# List installed SDKs
dotnet --list-sdks

# Show diagnostic information
dotnet --info

# Clear NuGet cache
dotnet nuget locals all --clear

# Force restore
dotnet restore --no-cache

# Check solution structure
dotnet sln list

# Add project to solution
dotnet sln add SkillForge.NewProject/SkillForge.NewProject.csproj

# Remove project from solution
dotnet sln remove SkillForge.OldProject/SkillForge.OldProject.csproj
```

---

## 📁 Project File Locations

```
✅ API:                   SkillForge.API/Program.cs
✅ Controllers:           SkillForge.API/Controllers/*.cs
✅ Domain Entities:       SkillForge.Domain/Entities/*.cs
✅ Repositories:          SkillForge.Infrastructure/Repositories/*.cs
✅ DbContext:             SkillForge.Infrastructure/Data/Contexts/SkillForgeDbContext.cs
✅ Tests:                 SkillForge.Tests/*.cs
✅ Swagger:               http://localhost:5000/swagger
✅ Health Check:          http://localhost:5000/health
✅ Logs:                  logs/skillforge-YYYY-MM-DD.txt
✅ Configuration:         SkillForge.API/appsettings*.json
✅ Docker:                ./Dockerfile & docker-compose.yml
```

---

## 🔐 Default Credentials (Development)

```
Postgres:
  Host: localhost
  Port: 5432
  Username: postgres
  Password: postgres
  Database: skillforge

Redis:
  Host: localhost
  Port: 6379
  No authentication (development)

PgAdmin:
  URL: http://localhost:5050
  Email: admin@skillforge.local
  Password: admin
```

---

## 🌐 API Examples

### Register User

```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "SecurePassword123!",
    "firstName": "John",
    "lastName": "Doe"
  }'
```

### Login

```bash
curl -X POST http://localhost:5000/api/auth/token \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "SecurePassword123!"
  }'
```

### Refresh Token

```bash
curl -X POST http://localhost:5000/api/auth/refresh \
  -H "Content-Type: application/json" \
  -d '{
    "refreshToken": "<your-refresh-token>"
  }'
```

### Health Check

```bash
curl http://localhost:5000/health
```

---

## 📊 Performance Monitoring

```bash
# Monitor CPU & Memory
dotnet-counters monitor -n SkillForge.API

# Trace performance
dotnet-trace collect -n SkillForge.API

# Analyze heap
dotnet-dump collect -n SkillForge.API

# Debug process
dotnet-dbg-mi
```

---

## 🎯 Useful Aliases (PowerShell)

Add to your PowerShell profile (`$PROFILE`):

```powershell
# Navigate to project
function sf { cd "E:\NexusLearn AI\SkillForge" }

# Build and run
function sfrun { sf; dotnet build; dotnet run --project SkillForge.API }

# Run tests
function sftest { sf; dotnet test }

# Clean build
function sfclean { sf; dotnet clean; rm -r -Force "*/bin", "*/obj" }

# Docker up
function sfdocker { sf; docker-compose up -d }

# Docker down
function sfdockerdown { sf; docker-compose down }
```

Use:
```bash
sf           # Go to project
sfrun        # Build & run
sftest       # Run tests
sfdocker     # Start Docker
```

---

## ✅ Pre-deployment Checklist

- [ ] `dotnet build --configuration Release` succeeds
- [ ] `dotnet test` passes all tests
- [ ] Environment variables configured (JWT_SECRET, HMAC_KEY, etc.)
- [ ] Docker image builds: `docker build -f Dockerfile -t skillforge-api:latest .`
- [ ] Docker containers run: `docker-compose up -d`
- [ ] API accessible on expected port
- [ ] Swagger docs load
- [ ] Health endpoint responds
- [ ] Database migrations applied
- [ ] Logs directory created
- [ ] Security headers configured
- [ ] HTTPS certificate configured (production)

---

## 📞 Getting Help

```bash
# Show command help
dotnet --help
dotnet build --help
dotnet test --help

# Check EF Core help
dotnet ef --help
dotnet ef database --help
dotnet ef migrations --help

# Docker help
docker --help
docker-compose --help
```

---

**Last Updated:** November 10, 2025
**Version:** 1.0.0

