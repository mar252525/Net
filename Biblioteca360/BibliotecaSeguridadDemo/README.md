# BibliotecaDockerDemo

Proyecto de aprendizaje de Docker utilizando
ASP.NET Core y .NET 8.

## Tecnologías

- C#
- ASP.NET Core
- .NET 8
- Visual Studio 2022 Professional
- Docker Desktop
- Docker Compose
- WSL2

## Requisitos

- SDK de .NET 8
- Docker Desktop
- WSL2 correctamente configurado

## Comprobar Docker

```powershell
docker --version
docker compose version
```

## Construir la imagen

Desde la carpeta BibliotecaDockerDemo:

```powershell
docker compose build
```

## Ejecutar la aplicación

```powershell
docker compose up -d
```

## Dirección de acceso

http://localhost:8090

## Comprobar el estado de salud

http://localhost:8090/salud

Desde PowerShell:

```powershell
Invoke-RestMethod http://localhost:8090/salud
```

## Consultar los registros

```powershell
docker compose logs web
```

## Actualizar la aplicación

```powershell
docker compose up -d --build
```

## Detener la aplicación

```powershell
docker compose stop
```

## Eliminar los contenedores del proyecto

```powershell
docker compose down
```

## Objetivo del proyecto

Aprender a construir imágenes, ejecutar
contenedores y administrar aplicaciones
mediante Docker Compose.