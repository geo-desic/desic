# Contains the BFF and the built frontend. Build it from the top-level solution directory: docker build -f src/Bff/Dockerfile -t desic-bff .

# This stage is used to build the frontend
FROM node:26-slim AS frontend
WORKDIR /web
COPY ["src/web/.npmrc", "src/web/package.json", "src/web/package-lock.json", "./"]
RUN npm ci
COPY src/web .
RUN npm run build

# This stage is used to build and publish the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Build.props", "Directory.Packages.props", "./"]
COPY ["src/Bff/Bff.csproj", "src/Bff/"]
COPY ["src/ServiceDefaults/ServiceDefaults.csproj", "src/ServiceDefaults/"]
RUN dotnet restore "./src/Bff/Bff.csproj"
# the code analysis exceptions, otherwise the build shows warnings for them
COPY .editorconfig .
COPY src/Bff src/Bff
COPY src/ServiceDefaults src/ServiceDefaults
# the build information (see Directory.Build.props), only set by the workflow
ARG CI GITHUB_REF GITHUB_RUN_ATTEMPT GITHUB_RUN_ID GITHUB_RUN_NUMBER GITHUB_SHA
RUN dotnet publish "./src/Bff/Bff.csproj" --no-restore -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
# the container only listens on http (tls is expected to be terminated by a reverse proxy / ingress), so https redirection is disabled
# and the proxy's X-Forwarded-Proto header is used, which is necessary for signing in
ENV HttpsRedirection__Enabled=false
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
# the keys that encrypt the session cookie; mount a volume here to keep users signed in when the container is replaced
RUN mkdir -p /home/app/.aspnet/DataProtection-Keys && chown -R $APP_UID:$APP_UID /home/app/.aspnet && chmod 700 /home/app/.aspnet/DataProtection-Keys
USER $APP_UID
COPY --from=publish /app/publish .
COPY --from=frontend /web/dist wwwroot
ENTRYPOINT ["dotnet", "Desic.Bff.dll"]
