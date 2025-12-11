# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files (excluding Tests for production build)
COPY Domain/Domain.csproj Domain/
COPY Application/Application.csproj Application/
COPY Infrastructure/Infrastructure.csproj Infrastructure/
COPY WebAPI/WebAPI.csproj WebAPI/

# Restore dependencies for WebAPI only (includes transitive dependencies)
RUN dotnet restore WebAPI/WebAPI.csproj

# Copy source code
COPY . .

# Build and publish
RUN dotnet publish WebAPI/WebAPI.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*

# Create non-root user for security
RUN adduser --disabled-password --gecos "" appuser

# Copy published app
COPY --from=build /app/publish .

# Set environment variables
# Railway injects PORT automatically, default to 5000 for local development
ENV ASPNETCORE_ENVIRONMENT=Production

# Switch to non-root user
USER appuser

# Entry point with dynamic port binding
# Railway will inject the PORT environment variable
ENTRYPOINT ["sh", "-c", "dotnet WebAPI.dll --urls=http://+:${PORT:-5000}"]
