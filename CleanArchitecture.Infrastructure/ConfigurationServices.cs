using CleanArchitecture.Application.Interface;
using CleanArchitecture.Infrastructure.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Reflection;

namespace CleanArchitecture.Infrastructure
{
    public static class ConfigurationServices
    {
        public static void AddInfrastructureServices(this IServiceCollection services)
        {
            // Registro del repositorio genérico
            services.AddScoped(typeof(IRepositoryBase<>), typeof(RepositoryBase<>));

            // Registro automático de repositorios concretos que implementan interfaces
            // que a su vez extienden IRepositoryBase<T>.
            var repoAssembly = typeof(RepositoryBase<>).Assembly;
            var types = repoAssembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.Namespace != null && t.Namespace.Contains("Repositories"));

            foreach (var impl in types)
            {
                var interfaces = impl.GetInterfaces()
                    .Where(i => i.IsInterface && i.GetInterfaces().Any(ii => ii.IsGenericType && ii.GetGenericTypeDefinition() == typeof(IRepositoryBase<>)))
                    .ToArray();

                foreach (var iface in interfaces)
                {
                    services.AddScoped(iface, impl);
                }
            }
        }
    }
}
