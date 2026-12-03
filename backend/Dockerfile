FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ParcelTracker.Api/ParcelTracker.Api.csproj ParcelTracker.Api/
RUN dotnet restore ParcelTracker.Api/ParcelTracker.Api.csproj
COPY ParcelTracker.Api/ ParcelTracker.Api/
RUN dotnet publish ParcelTracker.Api/ParcelTracker.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "ParcelTracker.Api.dll"]
