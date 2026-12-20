FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["ScraperApi.csproj", "./"]
RUN dotnet restore "ScraperApi.csproj"

COPY . ./
RUN dotnet publish "ScraperApi.csproj" --configuration Release --output /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

USER $APP_UID
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
EXPOSE 8080
ENTRYPOINT ["sh", "-c", "exec dotnet ScraperApi.dll --urls http://0.0.0.0:${PORT:-8080}"]
