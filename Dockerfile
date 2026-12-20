FROM node:22-slim AS frontend-build
WORKDIR /src/ScraperFront

COPY ScraperFront/package.json ScraperFront/package-lock.json ./
RUN npm ci

COPY ScraperFront/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api-build
WORKDIR /src

COPY ["ScraperApi/ScraperApi.csproj", "ScraperApi/"]
RUN dotnet restore "ScraperApi/ScraperApi.csproj"

COPY ScraperApi/ ScraperApi/
WORKDIR /src/ScraperApi
RUN dotnet publish "ScraperApi.csproj" --configuration Release --output /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=api-build /app/publish .
COPY --from=frontend-build /src/ScraperFront/dist/ScraperFront/browser/ ./wwwroot/

USER $APP_UID
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
EXPOSE 8080
ENTRYPOINT ["sh", "-c", "exec dotnet ScraperApi.dll --urls http://0.0.0.0:${PORT:-8080}"]
