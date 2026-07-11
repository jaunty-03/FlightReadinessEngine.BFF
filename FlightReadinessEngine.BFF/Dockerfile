# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["FlightReadinessEngine.BFF.csproj", "./"]
RUN dotnet restore "FlightReadinessEngine.BFF.csproj"

# Copy everything else and build
COPY . .
RUN dotnet build "FlightReadinessEngine.BFF.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "FlightReadinessEngine.BFF.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Copy published app
COPY --from=publish /app/publish .

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Expose port 8080 (GCP Cloud Run default)
EXPOSE 8080

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=40s --retries=3 \
  CMD curl --fail http://localhost:8080/api/readiness/health || exit 1

# Run the application
ENTRYPOINT ["dotnet", "FlightReadinessEngine.BFF.dll"]
