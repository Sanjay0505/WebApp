# Stage 1: Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080

# Stage 2: Build image
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
USER root

WORKDIR /src

# Copy the locally restored packages to avoid SSL issues
COPY ["packages/", "/root/.nuget/packages/"]

# Copy project file and source code
COPY ["WebApp/WebApp/WebApp.csproj", "WebApp/"]

# Restore using local packages (offline mode)
RUN dotnet restore "WebApp/WebApp.csproj" --no-cache

# Copy the rest of the application files
COPY ["WebApp/WebApp/", "WebApp/"]

WORKDIR "/src/WebApp"

# Build the project
RUN dotnet build "WebApp.csproj" -c $BUILD_CONFIGURATION -o /app/build /p:UseAppHost=false

# Stage 3: Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "WebApp.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Stage 4: Final runtime image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WebApp.dll"]
