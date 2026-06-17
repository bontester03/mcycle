# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore (copy only csproj/sln first for better layer caching).
COPY CycleCare.sln ./
COPY src/CycleCare.Domain/CycleCare.Domain.csproj src/CycleCare.Domain/
COPY src/CycleCare.Application/CycleCare.Application.csproj src/CycleCare.Application/
COPY src/CycleCare.Infrastructure/CycleCare.Infrastructure.csproj src/CycleCare.Infrastructure/
COPY src/CycleCare.Api/CycleCare.Api.csproj src/CycleCare.Api/
COPY tests/CycleCare.Tests/CycleCare.Tests.csproj tests/CycleCare.Tests/
RUN dotnet restore src/CycleCare.Api/CycleCare.Api.csproj

# Copy the rest and publish.
COPY . .
RUN dotnet publish src/CycleCare.Api/CycleCare.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CycleCare.Api.dll"]
