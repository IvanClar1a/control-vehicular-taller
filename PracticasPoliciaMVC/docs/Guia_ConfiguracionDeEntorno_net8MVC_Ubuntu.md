# Guía de Configuración del Entorno de Desarrollo (.NET 8 MVC en Ubuntu)

Documentación de referencia con todos los pasos, comandos y configuraciones realizadas para preparar el entorno de prácticas profesionales (**ASP.NET Core 8 MVC + Entity Framework Core + SQL Server + GitFlow**) sobre Ubuntu.

---

## 1. Instalación del SDK de .NET 8 y Herramientas EF

En **Ubuntu 26.04 (`resolute`)**, los repositorios por defecto incluyen versiones más recientes de .NET, por lo que se agrega el PPA oficial `dotnet/backports` para instalar la versión LTS requerida (**SDK .NET 8.0**):

```bash
# Agregar repositorio oficial de versiones LTS anteriores
sudo add-apt-repository ppa:dotnet/backports

# Actualizar índices e instalar el SDK de .NET 8
sudo apt update && sudo apt install -y dotnet-sdk-8.0

# Verificar instalación
dotnet --list-sdks
```

### Herramienta global de Entity Framework Core (`dotnet-ef`)
Necesaria para generar y ejecutar migraciones Code-First desde la consola:

```bash
dotnet tool install --global dotnet-ef --version 8.*

# Verificar versión instalada
dotnet ef --version
```

---

## 2. IDE: JetBrains Rider

Se utiliza **JetBrains Rider** como reemplazo nativo de Visual Studio Community en Linux.

```bash
# Instalación vía Snap
sudo snap install rider --classic
```

### Configuración inicial recomendada en Rider
* **Import Settings:** Seleccionar *Skip Import* para conservar los atajos nativos de desarrollo .NET.
* **Licencia:** Activar mediante cuenta educativa institucional de UTN (`@alu.frp.utn.edu.ar`) solicitada en `jetbrains.com/community/education` (acceso vía Webmail institucional de UTN FRP).
* **Formato de solución:** Usar `.sln` (en lugar de `.slnx`) para garantizar compatibilidad total con compañeros que utilicen Visual Studio en Windows.
* **Plantilla del proyecto:** `Web App (Model-View-Controller)` con **Target Framework `net8.0`** y **Auth: `No authentication`**.

---

## 3. Base de Datos: SQL Server 2022 en Docker

Para trabajar de forma local con **SQL Server** sin instalar dependencias pesadas en el sistema operativo, se ejecuta la imagen oficial de Microsoft dentro de un contenedor Docker.

### Instalación de Docker y permisos de usuario
```bash
sudo apt install -y docker.io
sudo systemctl enable --now docker
sudo usermod -aG docker $USER
```
*(Nota: Requiere cerrar sesión y volver a ingresar en Ubuntu para aplicar el grupo `docker` al usuario).*

### Creación y ejecución del contenedor SQL Server
```bash
docker run -e "ACCEPT_EULA=Y" \
  -e "MSSQL_SA_PASSWORD=TuPasswordFuerte123!" \
  -p 1433:1433 \
  --name sqlserver \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

### Comandos útiles de mantenimiento de Docker
* **Verificar que el servidor está corriendo:** `docker ps`
* **Encender el contenedor tras reiniciar la PC:** `docker start sqlserver`
* **Detener el contenedor para liberar RAM:** `docker stop sqlserver`

### Conexión desde el panel *Database* de Rider
* **Data Source:** Microsoft SQL Server
* **Host:** `localhost` | **Port:** `1433` | **Instance:** *(vacío)*
* **Authentication:** `User & Password`
* **User:** `sa` | **Password:** `TuPasswordFuerte123!`
* **Propiedad avanzada (SSL):** `trustServerCertificate = true`

### Cadena de conexión para `appsettings.Development.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=PracticasPoliciaDB;User Id=sa;Password=TuPasswordFuerte123!;TrustServerCertificate=True;"
  }
}
```

---

## 4. Control de Versiones: Git, GitFlow y Compatibilidad Multiplataforma

Configuración para trabajar en equipo entre desarrolladores en Linux y Windows utilizando el flujo **GitFlow** y Pull Requests en GitHub.

```bash
# Instalar extensión GitFlow
sudo apt install -y git-flow

# Evitar conflictos de saltos de línea (CRLF en Windows vs LF en Linux)
git config --global core.autocrlf input

# Verificar instalación
git flow version
```

### Flujo básico de trabajo con GitFlow
1. **Inicializar GitFlow en el repositorio:** `git flow init`
2. **Crear rama para una nueva funcionalidad:** `git flow feature start nombre-tarea`
3. **Subir rama a GitHub para Code Review / PR:** `git push -u origin feature/nombre-tarea`

---

## 5. Paquetes NuGet del Stack del Proyecto

Comandos para instalar las dependencias principales dentro de la carpeta del proyecto `.csproj`:

```bash
# Entity Framework Core (SQL Server + Herramientas de migración)
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.11
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.11

# Mapeo de entidades y DTOs/ViewModels
dotnet add package AutoMapper --version 13.0.1

# Logging estructurado
dotnet add package Serilog.AspNetCore --version 8.0.3

# Autenticación mediante tokens JWT
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.0.11
```

### Comandos frecuentes de Migraciones (Code-First)
```bash
# Crear una nueva migración a partir de los cambios en los Modelos/DbContext
dotnet ef migrations add NombreDeLaMigracion

# Aplicar las migraciones pendientes a la base de datos SQL Server
dotnet ef database update
```