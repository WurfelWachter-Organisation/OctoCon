# Build-Stufe: kompiliert und veröffentlicht die App
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY OctoCon.Web.csproj ./
RUN dotnet restore
COPY . ./
RUN dotnet publish OctoCon.Web.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# Laufzeit-Stufe: nur die ASP.NET-Core-Runtime, läuft als Nicht-Root-Benutzer
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_CLI_TELEMETRY_OPTOUT=1
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "OctoCon.Web.dll"]
