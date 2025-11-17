# Minimal Dockerfile for the API scaffold (adjust when you add csproj)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# copy everything and build the SkillForge.API project
COPY . ./
RUN dotnet restore "SkillForge.API/SkillForge.API.csproj"
RUN dotnet publish "SkillForge.API/SkillForge.API.csproj" -c Release -o /app/publish

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "SkillForge.API.dll"]
