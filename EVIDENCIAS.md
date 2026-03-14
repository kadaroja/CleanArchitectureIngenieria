# Evidencias - Patrón Repository

## Implementación del patrón Repository para entidades restantes

---

## 1. Interfaces (Capa Application - CleanArchitecture.Application/Interface/)

### IProductoRepository.cs
```csharp
namespace CleanArchitecture.Application.Interface
{
    public interface IProductoRepository : IRepositoryBase<Producto>
    {
    }
}
```

### IExistenciaRepository.cs
```csharp
namespace CleanArchitecture.Application.Interface
{
    public interface IExistenciaRepository : IRepositoryBase<Existencia>
    {
    }
}
```

### IMovimientoInventarioRepository.cs
```csharp
namespace CleanArchitecture.Application.Interface
{
    public interface IMovimientoInventarioRepository : IRepositoryBase<MovimientoInventario>
    {
    }
}
```

### IProveedorRepository.cs
```csharp
namespace CleanArchitecture.Application.Interface
{
    public interface IProveedorRepository : IRepositoryBase<Proveedor>
    {
    }
}
```

### IUnidadMedidaRepository.cs
```csharp
namespace CleanArchitecture.Application.Interface
{
    public interface IUnidadMedidaRepository : IRepositoryBase<UnidadMedida>
    {
    }
}
```

---

## 2. Implementaciones (Capa Infrastructure - CleanArchitecture.Infrastructure/Data/Repositories/)

### ProductoRepository.cs
```csharp
namespace CleanArchitecture.Infrastructure.Data.Repositories
{
    public class ProductoRepository : RepositoryBase<Producto>, IProductoRepository
    {
        public ProductoRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
```

### ExistenciaRepository.cs
```csharp
namespace CleanArchitecture.Infrastructure.Data.Repositories
{
    public class ExistenciaRepository : RepositoryBase<Existencia>, IExistenciaRepository
    {
        public ExistenciaRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
```

### MovimientoInventarioRepository.cs
```csharp
namespace CleanArchitecture.Infrastructure.Data.Repositories
{
    public class MovimientoInventarioRepository : RepositoryBase<MovimientoInventario>, IMovimientoInventarioRepository
    {
        public MovimientoInventarioRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
```

### ProveedorRepository.cs
```csharp
namespace CleanArchitecture.Infrastructure.Data.Repositories
{
    public class ProveedorRepository : RepositoryBase<Proveedor>, IProveedorRepository
    {
        public ProveedorRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
```

### UnidadMedidaRepository.cs
```csharp
namespace CleanArchitecture.Infrastructure.Data.Repositories
{
    public class UnidadMedidaRepository : RepositoryBase<UnidadMedida>, IUnidadMedidaRepository
    {
        public UnidadMedidaRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
```

---

## 3. Registro en Inyección de Dependencias (ConfigurationServices.cs)

```csharp
public static void AddInfrastructureServices(this IServiceCollection services)
{
    services.AddScoped(typeof(IRepositoryBase<>), typeof(RepositoryBase<>));
    services.AddScoped<IAlmacenRepository, AlmacenRepository>();
    services.AddScoped<ICategoriaRepository, CategoriaRepository>();
    services.AddScoped<IProductoRepository, ProductoRepository>();
    services.AddScoped<IExistenciaRepository, ExistenciaRepository>();
    services.AddScoped<IMovimientoInventarioRepository, MovimientoInventarioRepository>();
    services.AddScoped<IProveedorRepository, ProveedorRepository>();
    services.AddScoped<IUnidadMedidaRepository, UnidadMedidaRepository>();
}
```

---

## 4. Resumen de archivos creados

| Capa | Archivo | Entidad |
|------|---------|---------|
| Application | IProductoRepository.cs | Producto |
| Application | IExistenciaRepository.cs | Existencia |
| Application | IMovimientoInventarioRepository.cs | MovimientoInventario |
| Application | IProveedorRepository.cs | Proveedor |
| Application | IUnidadMedidaRepository.cs | UnidadMedida |
| Infrastructure | ProductoRepository.cs | Producto |
| Infrastructure | ExistenciaRepository.cs | Existencia |
| Infrastructure | MovimientoInventarioRepository.cs | MovimientoInventario |
| Infrastructure | ProveedorRepository.cs | Proveedor |
| Infrastructure | UnidadMedidaRepository.cs | UnidadMedida |

---

## 5. Verificación de compilación

```bash
dotnet build
```

**Resultado esperado:** Compilación correcta sin errores.

---

## 6. Crear commits para GitHub

**Primero** configura tu identidad (si no lo has hecho):
```bash
git config user.email "tu@email.com"
git config user.name "Tu Nombre"
```

**Luego** ejecuta:

```bash
# Agregar archivos del patrón Repository
git add CleanArchitecture.Application/Interface/IProductoRepository.cs
git add CleanArchitecture.Application/Interface/IExistenciaRepository.cs
git add CleanArchitecture.Application/Interface/IMovimientoInventarioRepository.cs
git add CleanArchitecture.Application/Interface/IProveedorRepository.cs
git add CleanArchitecture.Application/Interface/IUnidadMedidaRepository.cs
git add CleanArchitecture.Infrastructure/Data/Repositories/*.cs
git add CleanArchitecture.Infrastructure/ConfigurationServices.cs
git add EVIDENCIAS.md

# Crear commit
git commit -m "feat: Implementar patrón Repository para entidades Producto, Existencia, MovimientoInventario, Proveedor y UnidadMedida"

# Subir a GitHub
git push origin master
```

**Commits visibles en GitHub** mostrarán los cambios realizados.
