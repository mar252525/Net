# Biblioteca360.Web1

Aplicación web de gestión bibliotecaria desarrollada con ASP.NET Core MVC y .NET 8, dentro de la solución Biblioteca360. Este proyecto forma parte de las prácticas del curso de programación .NET y del laboratorio local de Docker.

## Funcionalidades

- Catálogo de libros: consulta, búsqueda por título o autor, alta, edición y eliminación según los permisos.
- Gestión de socios, préstamos, devoluciones y multas.
- Panel de estadísticas e historial de préstamos.
- Autenticación con ASP.NET Core Identity y autorización mediante los roles Administrador, Bibliotecario y Direccion.
- Persistencia con Entity Framework Core y SQLite.
- Ejecución local con Visual Studio o mediante Docker Compose y HTTPS.

## Tecnologías y requisitos

| Tecnología | Uso |
| --- | --- |
| Visual Studio 2022 Professional | Desarrollo y depuración |
| SDK de .NET 8 | Compilación y ejecución |
| ASP.NET Core MVC y Razor | Controladores, modelos y vistas |
| Bootstrap | Interfaz web |
| Entity Framework Core 8 | Acceso a datos |
| SQLite | Datos de biblioteca y de Identity |
| ASP.NET Core Identity | Inicio de sesión y roles |
| Docker Desktop y WSL2 | Contenedores Linux en Windows |
| Git | Control de versiones |

En Visual Studio debe estar instalada la carga de trabajo **ASP.NET y desarrollo web** y el SDK de .NET 8. Para el laboratorio Docker, debe estar iniciada la aplicación Docker Desktop.

Este README documenta la configuración local del curso. No es una guía de despliegue público ni pretende certificar la seguridad de producción.

## Estructura de la solución

```text
Biblioteca360/
├── Biblioteca360.sln
├── .dockerignore
├── .gitignore                 # Recomendado en la raíz de la solución
├── Biblioteca360.Core/
├── Biblioteca360.Datos/
├── Biblioteca360.Servicios/
├── Biblioteca360.Escritorio/
├── Biblioteca360.Tests/
└── Biblioteca360.Web1/
    ├── Controllers/
    ├── Identidad/
    ├── Models/
    ├── Views/
    ├── wwwroot/
    ├── Biblioteca360.Web1.csproj
    ├── Program.cs
    ├── appsettings.json
    ├── Dockerfile
    ├── compose.yaml
    └── README.md
```

La solución puede contener otros proyectos y pruebas. Docker publica únicamente Biblioteca360.Web1 y sus dependencias.

## 1. Ejecución desde Visual Studio

1. Abrir Biblioteca360.sln.
2. En el Explorador de soluciones, hacer clic derecho en Biblioteca360.Web1 y seleccionar **Establecer como proyecto de inicio**.
3. Verificar que las bases SQLite existentes estén en las rutas configuradas por BibliotecaContext y ConfiguracionIdentidad.
4. Compilar la solución o el proyecto web.
5. Pulsar F5 para depurar o Ctrl + F5 para ejecutar sin depuración.
6. Acceder a la URL de HTTPS mostrada por Visual Studio.

Desde la terminal de PowerShell, situada en la raíz de la solución, también se puede comprobar la compilación:

```powershell
dotnet restore .\Biblioteca360.Web1\Biblioteca360.Web1.csproj
dotnet build .\Biblioteca360.Web1\Biblioteca360.Web1.csproj -c Release
```

No ejecutar migraciones automáticamente para repetir este laboratorio. Se reutilizan las bases existentes cuyo esquema es compatible con el proyecto.

## 2. Arquitectura del laboratorio Docker

```text
Navegador de Windows
        |
https://localhost:8443
        |
Docker Compose (biblioteca360-web)
        |
Biblioteca360.Web1 (.NET 8)
        |
Core / Servicios / Datos / Identity
        |
        +-- /datos  -> copias locales de SQLite
        +-- /certs  -> certificado HTTPS (solo lectura)
        +-- /claves -> volumen persistente de Data Protection
```

El Dockerfile utiliza dos etapas: el SDK de .NET 8 para publicar el proyecto y el runtime ASP.NET Core 8 para ejecutarlo. La aplicación se ejecuta con el usuario no privilegiado definido por la imagen.

El contexto de compilación de Compose es la raíz de la solución:

```yaml
build:
  context: ..
  dockerfile: Biblioteca360.Web1/Dockerfile
```

El archivo .dockerignore debe estar en esa raíz para excluir archivos sensibles y de compilación.

## 3. Preparación inicial de datos y certificado (una sola vez)

Si ya funciona Biblioteca360 en Docker, omitir esta sección y pasar a la sección 4.

### Bases de datos

La ruta original habitual del catálogo en Windows es:

```text
%LOCALAPPDATA%\Biblioteca360\biblioteca.db
```

Identity utiliza una base independiente. Comprobar su nombre y ubicación reales en ConfiguracionIdentidad y en la instalación que ya funciona. No crear un archivo vacío ni cambiar el nombre a ciegas: debe contener el esquema de Identity y los usuarios existentes.

Crear una carpeta de laboratorio aislada:

```powershell
$env:BIBLIO_DATOS_DIR = "$env:LOCALAPPDATA\Biblioteca360DockerLab\datos"
New-Item -ItemType Directory -Force -Path $env:BIBLIO_DATOS_DIR
```

Con la aplicación web, la aplicación de escritorio y los editores de SQLite cerrados, copiar mediante el Explorador de Windows las dos bases existentes a esa carpeta vacía. Conservar sus nombres y los posibles archivos auxiliares de SQLite (-wal, -shm o -journal). No sobrescribir una copia de laboratorio que ya contenga datos.

```powershell
Get-ChildItem -LiteralPath $env:BIBLIO_DATOS_DIR -Force
```

En compose.yaml, Biblioteca__RutaDatos y Biblioteca__RutaIdentidad deben apuntar a los nombres exactos de esos archivos dentro de /datos. El sistema Linux distingue mayúsculas y minúsculas.

Las bases originales y las copias del laboratorio son independientes. Los cambios hechos en Docker no se sincronizan automáticamente con las bases originales de Windows.

### Certificado HTTPS de desarrollo

Ejecutar únicamente si todavía no existe el certificado del laboratorio:

```powershell
dotnet dev-certs https --trust
$env:BIBLIO_CERT_DIR = "$env:LOCALAPPDATA\Biblioteca360DockerLab\certs"
New-Item -ItemType Directory -Force -Path $env:BIBLIO_CERT_DIR
$clave = Read-Host "Contraseña del certificado" -AsSecureString
$env:BIBLIO_CERT_PASSWORD = [System.Net.NetworkCredential]::new("", $clave).Password
dotnet dev-certs https -ep "$env:BIBLIO_CERT_DIR\biblioteca.pfx" -p $env:BIBLIO_CERT_PASSWORD
Test-Path "$env:BIBLIO_CERT_DIR\biblioteca.pfx" -PathType Leaf
```

Conservar la contraseña de forma segura. No guardar el certificado ni su contraseña en Git. El certificado de desarrollo está destinado a localhost, no a Internet.

## 4. Iniciar Docker (uso habitual)

1. Abrir Docker Desktop.
2. Abrir PowerShell en Visual Studio (Ver → Terminal).
3. Desde la raíz de Biblioteca360, entrar en el proyecto web:

```powershell
cd .\Biblioteca360.Web1
```

Si ya estás dentro de esa carpeta, no repetir el comando. Comprobar que Dockerfile y compose.yaml estén allí:

```powershell
Test-Path .\Dockerfile
Test-Path .\compose.yaml
```

En cada terminal nueva, establecer las variables que necesita Compose:

```powershell
$env:BIBLIO_DATOS_DIR = "$env:LOCALAPPDATA\Biblioteca360DockerLab\datos"
$env:BIBLIO_CERT_DIR = "$env:LOCALAPPDATA\Biblioteca360DockerLab\certs"
$clave = Read-Host "Contraseña del certificado" -AsSecureString
$env:BIBLIO_CERT_PASSWORD = [System.Net.NetworkCredential]::new("", $clave).Password
```

Introducir la misma contraseña que se utilizó para generar biblioteca.pfx. No generar de nuevo el certificado ni copiar de nuevo las bases cada vez.

Verificar archivos y configuración:

```powershell
Get-ChildItem -LiteralPath $env:BIBLIO_DATOS_DIR
Test-Path "$env:BIBLIO_CERT_DIR\biblioteca.pfx" -PathType Leaf
docker compose config --quiet
```

Construir y arrancar:

```powershell
docker compose up -d --build
docker compose ps -a
docker compose logs --tail 50 web
```

Abrir [https://localhost:8443](https://localhost:8443) o acceder al [catálogo](https://localhost:8443/Practica).

Resultado esperado: contenedor en estado Up, puerto 8443 publicado en 127.0.0.1 y mensaje de inicio de ASP.NET Core. Utilizar las cuentas y roles existentes en la copia de Identity.

## 5. Comandos de uso diario

Ejecutar los comandos desde Biblioteca360.Web1, con las variables de entorno configuradas.

| Comando | Función |
| --- | --- |
| `docker compose up -d` | Crear o iniciar el contenedor existente con la imagen disponible |
| `docker compose up -d --build` | Reconstruir y aplicar cambios del código |
| `docker compose stop` | Detener sin eliminar el contenedor |
| `docker compose start` | Iniciar contenedores ya creados |
| `docker compose ps -a` | Mostrar el estado de todos los contenedores del proyecto |
| `docker compose logs --tail 80 web` | Consultar los registros recientes |
| `docker compose logs -f web` | Seguir los registros en tiempo real (Ctrl + C para salir) |
| `docker stats --no-stream` | Consultar consumo de recursos |
| `docker compose down` | Eliminar contenedores y la red de este proyecto, conservando el almacenamiento externo y los volúmenes nombrados |

No utilizar `docker compose down -v` ni limpiezas globales de Docker para solucionar errores: se podría perder el volumen de claves u otros recursos.

## 6. Pruebas y diagnóstico

Desde la raíz de la solución, ejecutar las pruebas unitarias del núcleo:

```powershell
dotnet test .\Biblioteca360.Tests
```

Revisar la configuración de cualquier proyecto de pruebas de integración antes de ejecutarlo, para que use datos de prueba aislados.

### Comprobación manual

- [ ] Biblioteca360 se abre mediante HTTPS.
- [ ] El catálogo consulta los libros.
- [ ] El inicio de sesión funciona.
- [ ] Cada rol recibe los permisos correspondientes.
- [ ] Se puede registrar un libro ficticio en la copia de laboratorio.
- [ ] Tras `docker compose down` y `docker compose up -d`, el libro de prueba permanece.
- [ ] Las claves de Data Protection se conservan; una sesión aún válida puede reutilizarse tras recrear el contenedor.
- [ ] Las bases originales de Windows no han sido modificadas por Docker.

### Errores habituales

| Error | Comprobación |
| --- | --- |
| MSB1009 | Confirmar la carpeta y la ruta real al .csproj |
| no configuration file provided | Entrar en Biblioteca360.Web1 y verificar compose.yaml |
| BIBLIO_* is missing | Volver a configurar las variables en la terminal actual |
| Restarting | Consultar los logs antes de cambiar el código |
| No se encuentra la base de datos de Identity | Comparar el nombre real del archivo, el montaje /datos y Biblioteca__RutaIdentidad |
| Error de certificado | Verificar biblioteca.pfx, su contraseña y la confianza local |
| No conecta el navegador | Revisar el estado, los registros y el puerto 8443 |

```powershell
docker compose ps -a
docker compose logs --tail 80 web
Test-NetConnection 127.0.0.1 -Port 8443
```

Si es necesario comprobar qué archivos ve Docker, detener antes el servicio web y usar:

```powershell
docker compose stop web
docker compose run --rm --no-deps --entrypoint sh web -c 'ls -la /datos; printenv Biblioteca__RutaIdentidad'
docker compose up -d
```

## 7. Seguridad y control de versiones

- No guardar en Git contraseñas, cadenas de conexión con secretos, bases de datos reales, certificados privados ni claves de Data Protection.
- No compartir la salida completa de `docker inspect` o `docker compose config`: puede revelar variables sensibles. Para validar Compose utilizar `config --quiet`.
- Mantener la publicación del puerto en localhost durante el laboratorio.
- Guardar cualquier secreto de desarrollo fuera del código, por ejemplo, con Secret Manager o variables de entorno.
- Conservar en Git el código, las vistas, las migraciones existentes, Dockerfile, compose.yaml, README.md y configuraciones sin secretos.
- Antes de un despliegue público, revisar versiones de .NET e imágenes con soporte vigente, HTTPS de producción, almacenamiento de datos y gestión de secretos.

Desde la raíz de la solución, comprobar los cambios antes de guardarlos:

```powershell
git status
git diff --staged
```

El .gitignore no deja de rastrear archivos que ya fueron añadidos a Git. Si una credencial se incluyó anteriormente, debe revisarse su exposición y cambiarse; no basta con añadir una exclusión.

## Estado

Laboratorio local de Biblioteca360 con Docker, HTTPS, SQLite e Identity, basado en las prácticas de los manuales 5, 6 y 7 del curso. No se presupone que todas las pruebas de aceptación estén superadas; registrar el resultado real al ejecutarlas.
