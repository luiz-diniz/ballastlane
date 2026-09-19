# Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY TaskManager.slnx ./
COPY src/TaskManager.Api/TaskManager.Api.csproj src/TaskManager.Api/
COPY tests/TaskManager.Tests/TaskManager.Tests.csproj tests/TaskManager.Tests/
RUN dotnet restore src/TaskManager.Api/TaskManager.Api.csproj

COPY . .
RUN dotnet publish src/TaskManager.Api/TaskManager.Api.csproj -c Release -o /app/publish

# Run
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# The runtime image ships without an HTTP client; the compose healthcheck needs one.
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

# The SQLite file lives on a volume so tasks survive a container restart.
RUN mkdir -p /data
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ConnectionStrings__Default="Data Source=/data/taskmanager.db"

EXPOSE 8080
ENTRYPOINT ["dotnet", "TaskManager.Api.dll"]
