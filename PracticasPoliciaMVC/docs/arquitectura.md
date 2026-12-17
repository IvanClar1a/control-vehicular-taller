# Arquitectura y Diseño Técnico — Control Vehicular y Taller

## 1. Descripción General
Sistema web desarrollado en **.NET 8 (ASP.NET Core MVC)** con **SQL Server 2022 (Docker)** para gestionar la flota vehicular, las órdenes de ingreso a taller, el stock de repuestos y el historial de fallas/reparaciones por unidad.

---

## 2. Arquitectura y Patrones Aplicados
El proyecto sigue el patrón **MVC** desacoplando el acceso a datos y la presentación mediante capas bien definidas:

* **Models (`Models/`):** Entidades de dominio mapeadas a SQL Server mediante **Entity Framework Core (Code-First)**.
* **Data (`Data/`):** `ApplicationDbContext` con configuración de índices únicos y relaciones.
* **Repositories (`Repositories/`):** Implementación del **Patrón Repository** (`IVehiculoRepository`, `VehiculoRepository`) con consultas asíncronas y **LINQ** para aislar el `DbContext` de los controladores.
* **DTOs (`DTOs/`):** Objetos de transferencia de datos para validar formularios y evitar exponer entidades directamente en las vistas.
* **Mappings (`Mappings/`):** Perfiles de **AutoMapper** (`MappingProfile`) para transformar entidades ↔ DTOs.
* **Controllers (`Controllers/`):** Orquestan las peticiones HTTP utilizando **Inyección de Dependencias**.
* **Views (`Views/`):** Interfaz web con **Razor** y **Bootstrap 5**.

---

## 3. Modelo de Datos (Normalización 3FN)

| Tabla | Claves / Índices | Propósito |
| :--- | :--- | :--- |
| **`Vehiculos`** | `PK: Id`, `UX: Patente` | Ficha técnica de cada unidad (marca, modelo, año, kilometraje, estado). |
| **`OrdenesTaller`** | `PK: Id`, `FK: VehiculoId` | Cada ingreso al taller: fecha, km de ingreso, falla reportada, trabajo realizado y estado. |
| **`Repuestos`** | `PK: Id`, `UX: Codigo` | Catálogo de repuestos con stock actual y precio unitario. |
| **`DetallesRepuestosOrden`** | `PK: Id`, `FK: OrdenTallerId`, `FK: RepuestoId` | Tabla intermedia que registra qué repuestos y en qué cantidad se usaron en cada orden, guardando el precio histórico. |

### Diagrama Entidad-Relación (DER)
*(Tip: Exportá el diagrama desde Rider o DBeaver como `docs/der-base-datos.png` y descomentá la línea de abajo)*
<!-- ![Diagrama Entidad-Relación](./der-base-datos.png) -->

---

## 4. Estructura de Carpetas del Proyecto
```text
PracticasPoliciaMVC/
├── Controllers/       # Controladores MVC
├── Data/              # ApplicationDbContext
├── docs/              # Guías de entorno, arquitectura y diagramas
├── DTOs/              # Objetos de transferencia y validación
├── Mappings/          # Perfiles de AutoMapper
├── Migrations/        # Historial de migraciones Code-First
├── Models/            # Entidades de dominio
├── Repositories/      # Interfaces e implementaciones del Patrón Repository
└── Views/             # Vistas Razor + Bootstrap