Proporciona una abstracción para operaciones CRUD sobre entidades, aislando la lógica de acceso a datos (Entity Framework / `ApplicationDbContext`) de la lógica de negocio.
Facilita pruebas (mocking) y cambio de la capa de persistencia sin afectar la capa de aplicación o presentación.
Archivos creados
`CleanArchitecture.Application/Interface/IUnidadMedidaRepository.cs`
`CleanArchitecture.Application/Interface/IProductoRepository.cs`
`CleanArchitecture.Application/Interface/IProveedorRepository.cs`
`CleanArchitecture.Application/Interface/IExistenciaRepository.cs`
`CleanArchitecture.Application/Interface/IMovimientoInventarioRepository.cs`
`CleanArchitecture.Infrastructure/Data/Repositories/UnidadMedidaRepository.cs`
`CleanArchitecture.Infrastructure/Data/Repositories/ProductoRepository.cs`
`CleanArchitecture.Infrastructure/Data/Repositories/ProveedorRepository.cs`
`CleanArchitecture.Infrastructure/Data/Repositories/ExistenciaRepository.cs`
`CleanArchitecture.Infrastructure/Data/Repositories/MovimientoInventarioRepository.cs`
Archivos modificados
`CleanArchitecture.Infrastructure/ConfigurationServices.cs`  (registro DI automatizado)
Fragmentos clave (ejemplo)
Interfaz genérica de repositorio: `CleanArchitecture.Application/Interface/IRepositoryBase.cs`
Implementación base: `CleanArchitecture.Infrastructure/Data/Repositories/RepositoryBase.cs`
Cómo se conecta el Repository con las capas
Capa Application define las interfaces de repositorio (`IProductoRepository`, etc.) y consume `IRepositoryBase<T>` en servicios.
Capa Infrastructure implementa las interfaces concretas (`ProductoRepository`), heredando de `RepositoryBase<T>` que usa `ApplicationDbContext` de EF Core.
`CleanArchitecture.Infrastructure.ConfigurationServices.AddInfrastructureServices` registra las implementaciones en el contenedor DI para que las capas superiores inyecten las interfaces.
