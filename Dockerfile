FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY src/ClothingStore.Api/ClothingStore.Api.csproj ./ClothingStore.Api/
RUN dotnet restore ClothingStore.Api/ClothingStore.Api.csproj
COPY src/ClothingStore.Api/ ./ClothingStore.Api/
RUN dotnet publish ClothingStore.Api/ClothingStore.Api.csproj -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "ClothingStore.Api.dll"]
