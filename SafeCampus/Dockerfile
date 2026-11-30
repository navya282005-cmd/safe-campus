# Multi-stage Dockerfile for Render / Railway / Fly.io
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY SafeCampus.csproj ./
RUN dotnet restore SafeCampus.csproj -p:TargetFramework=net8.0

COPY . ./
RUN dotnet publish SafeCampus.csproj -c Release -f net8.0 -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

# Render & Railway inject PORT; default to 8080
CMD ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-8080} dotnet SafeCampus.dll"]
