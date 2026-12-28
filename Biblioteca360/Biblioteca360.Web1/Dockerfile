# ETAPA 1: COMPILACIÓN Y PUBLICACIÓN

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY . .

RUN dotnet publish Biblioteca360.Web1/Biblioteca360.Web1.csproj \
    -c Release \
    -o /app/publish


# ETAPA 2: EJECUCIÓN

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

RUN mkdir -p /datos /claves \
    && chown app:app /datos /claves \
    && chmod 700 /claves

EXPOSE 8443

USER $APP_UID

ENTRYPOINT ["dotnet", "Biblioteca360.Web1.dll"]