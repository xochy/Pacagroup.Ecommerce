using Microsoft.Extensions.DependencyInjection;
using Pacagroup.Ecommerce.Persistence.Context;
using Pacagroup.Ecommerce.Application.Interface.Persisntence;
using Pacagroup.Ecommerce.Persistence.Repositories;
using Pacagroup.Ecommerce.Persistence.Interceptors;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Pacagroup.Ecommerce.Persistence
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<DapperContext>();

            services.AddScoped<AuditableEntitySaveChangesInterceptor>();
            services.AddDbContext<ApplicationDBContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("NorthwindConnection"),
                    sqlOptions => sqlOptions.MigrationsAssembly(typeof(ApplicationDBContext).Assembly.FullName)));

            services.AddScoped<ICustomersRepository, CustomersRepository>();
            services.AddScoped<IUsersRepository, UsersRepository>();
            services.AddScoped<ICategoriesRepository, CategoriesRepository>();
            services.AddScoped<IDiscountRepository, DiscountRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
