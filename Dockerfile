# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["src/StatsApi/StatsApi.csproj", "src/StatsApi/"]
RUN dotnet restore "src/StatsApi/StatsApi.csproj"

# Copy source code and build
COPY src/StatsApi/ src/StatsApi/
WORKDIR "/src/src/StatsApi"
RUN dotnet build "StatsApi.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "StatsApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

# Security: Create non-root user
RUN groupadd -r appuser && useradd -r -g appuser appuser

WORKDIR /app

# Copy published app
COPY --from=publish /app/publish .

# Security: Change ownership and set read-only where possible
RUN chown -R appuser:appuser /app

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    APP_VERSION=1.0.0 \
    GIT_SHA=unknown

# Expose port (non-privileged port)
EXPOSE 8080

# Security: Run as non-root user
USER appuser

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/healthz || exit 1

ENTRYPOINT ["dotnet", "StatsApi.dll"]
