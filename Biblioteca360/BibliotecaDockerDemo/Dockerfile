# ETAPA 1: COMPILAR LA APLICACIÓN
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY . .

RUN dotnet publish BibliotecaDockerDemo.csproj -c Release -o /app/publish


# ETAPA 2: EJECUTAR LA APLICACIÓN
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "BibliotecaDockerDemo.dll"]