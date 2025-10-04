# ----------------------------------------------------------------------
# 1. BUILD STAGE: Used to compile and publish the application
# ----------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release

# Set the working directory to /src/app. All subsequent commands will
# be run relative to this path within the container.
WORKDIR /src/app

# Since the Dockerfile is in the same directory as GalagaAPI.csproj (the build context root),
# we only need to copy the project file directly.
# The source path is relative to the build context (which is now GalagaAPI/).
# The destination path is relative to WORKDIR (/src/app).
COPY ["GalagaAPI.csproj", "./"]

# Restore dependencies using the relative path inside the container.
RUN dotnet restore "GalagaAPI.csproj"

# Copy the rest of the application source code (also from context root to container WORKDIR)
COPY . .

# Build and Publish
# Since the WORKDIR is already /src/app and it contains GalagaAPI.csproj,
# we can run build/publish directly against the project file.
RUN dotnet build "GalagaAPI.csproj" -c $BUILD_CONFIGURATION -o /app/build
RUN dotnet publish "GalagaAPI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false


# ----------------------------------------------------------------------
# 2. FINAL STAGE: Creates the smaller, secure runtime image
# ----------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
# Note: Setting user/port from the base image is usually sufficient, but good to include.
# USER $APP_UID # Commented out as $APP_UID may not be defined or necessary
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Copy the published output from the build stage
COPY --from=build /app/publish .

# Define the command to run when the container starts
ENTRYPOINT ["dotnet", "GalagaAPI.dll"]