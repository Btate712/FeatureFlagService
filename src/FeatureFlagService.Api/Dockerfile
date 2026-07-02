FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /repo

COPY global.json .
COPY FeatureFlagService.slnx .
COPY src/ src/

RUN dotnet restore src/FeatureFlagService.Api/FeatureFlagService.Api.csproj

RUN dotnet publish src/FeatureFlagService.Api/FeatureFlagService.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "FeatureFlagService.Api.dll"]
