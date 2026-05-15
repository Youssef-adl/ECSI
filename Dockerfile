# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copy solution and project files
COPY *.sln .
COPY ECS_Informatique/ECS_Informatique.csproj ECS_Informatique/

# Restore dependencies
RUN dotnet restore

# Copy the rest of the files and build
COPY . .
RUN dotnet publish ECS_Informatique/ECS_Informatique.csproj -c Release -o /app

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .

# Expose the port (Render uses PORT env var)
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "ECS_Informatique.dll"]
