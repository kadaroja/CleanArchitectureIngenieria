# Explicación - Patrón Repository

## 1) ¿Qué hace el patrón Repository en este proyecto?

El patrón **Repository** abstrae el acceso a datos y oculta los detalles de la persistencia (Entity Framework, base de datos). En este proyecto:

- **Centraliza las operaciones CRUD** (Create, Read, Update, Delete) para cada entidad
- **Desacopla** la lógica de negocio (Application) de la tecnología de acceso a datos (Infrastructure)
- **Facilita pruebas** al permitir inyectar implementaciones mock en lugar de usar la base de datos real
- Cada repositorio hereda de `IRepositoryBase<T>` y ofrece métodos como `Get`, `GetAll`, `Add`, `Update`, `Delete`, `Save` y `SaveAsync`

Los servicios de aplicación (por ejemplo `CategoriaServices`, `UnidadMedidaServices`) usan las interfaces del repositorio sin conocer si los datos vienen de SQL Server, SQLite u otra fuente.

---

## 2) ¿Qué archivos creaste/modificaste para implementarlo?

### Archivos creados

**Interfaces (capa Application):**
- `CleanArchitecture.Application/Interface/IProductoRepository.cs`
- `CleanArchitecture.Application/Interface/IExistenciaRepository.cs`
- `CleanArchitecture.Application/Interface/IMovimientoInventarioRepository.cs`
- `CleanArchitecture.Application/Interface/IProveedorRepository.cs`
- `CleanArchitecture.Application/Interface/IUnidadMedidaRepository.cs`

**Implementaciones (capa Infrastructure):**
- `CleanArchitecture.Infrastructure/Data/Repositories/ProductoRepository.cs`
- `CleanArchitecture.Infrastructure/Data/Repositories/ExistenciaRepository.cs`
- `CleanArchitecture.Infrastructure/Data/Repositories/MovimientoInventarioRepository.cs`
- `CleanArchitecture.Infrastructure/Data/Repositories/ProveedorRepository.cs`
- `CleanArchitecture.Infrastructure/Data/Repositories/UnidadMedidaRepository.cs`

### Archivo modificado

- `CleanArchitecture.Infrastructure/ConfigurationServices.cs` — se agregó el registro en inyección de dependencias para los 5 repositorios nuevos

---

## 3) ¿Cómo se conecta el Repository con la capa de infraestructura y la capa de aplicación?

**Capa Application:**
- Define las interfaces (`IProductoRepository`, etc.) que extienden `IRepositoryBase<T>`
- Los servicios (por ejemplo `UnidadMedidaServices`) reciben estas interfaces por constructor
- Application no referencia a Entity Framework ni a la base de datos; solo usa las interfaces

**Capa Infrastructure:**
- Implementa las interfaces con clases concretas (`ProductoRepository`, etc.) que heredan de `RepositoryBase<T>`
- Usa `ApplicationDbContext` y `DbSet<T>` de Entity Framework para acceder a la base de datos
- Cada implementación delega las operaciones en `RepositoryBase<T>` (Get, GetAll, Add, Update, Delete)

**Conexión (Inyección de dependencias):**
- En `ConfigurationServices` (Infrastructure) se registra: `services.AddScoped<IProductoRepository, ProductoRepository>()`
- En `Program.cs` se llama `AddInfrastructureServices()`, que registra estos servicios
- Cuando un controller o servicio pide `IProductoRepository`, el contenedor de DI inyecta `ProductoRepository`

**Flujo:** Controller → Service (Application) → IRepository (interface) → Repository (Infrastructure) → DbContext → Base de datos

---

## 4) ¿Qué dificultades tuviste y cómo las resolviste (si aplica)?

- **Base de datos LocalDB no disponible:** Los endpoints devolvían error 500 porque LocalDB no estaba configurado o no estaba en ejecución. Se configuró SQLite para el entorno Development en `appsettings.Development.json` (`DatabaseProvider: "SQLite"` y `Data Source=inventario.db`), se agregó el paquete `Microsoft.EntityFrameworkCore.Sqlite` y se usó `EnsureCreated()` para crear la base de datos automáticamente al iniciar.

- **Puerto en uso:** La API no iniciaba porque el puerto 5210 ya estaba ocupado. Se modificó `launchSettings.json` para usar el puerto 5211.

- **Bloqueo de archivos al compilar:** Al ejecutar la aplicación y ejecutar `dotnet build` después, los archivos quedaban bloqueados por el proceso en ejecución. La solución fue detener la aplicación antes de compilar.
