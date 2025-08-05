namespace Pacagroup.Ecommerce.Services.WebApi.Modules.HealthCheck
{
    public static class HealthCheckExtensions
    {
        public static IServiceCollection AddHealthCheck(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("NorthwindConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'NorthwindConnection' is not configured.");
            }

            services.AddHealthChecks()
            .AddSqlServer(
                connectionString,
                name: "Pacagroup.Ecommerce",
                tags: new[] { "database" }
            )
            .AddRedis(
                configuration.GetConnectionString("RedisConnection"),
                name: "Pacagroup.Ecommerce.Redis",
                tags: new[] { "redis" }
            )
            .AddCheck<HealthCheckCustom>("HealthCheckCustom", tags: new[] { "custom" });

            services.AddHealthChecksUI()
                .AddInMemoryStorage();

            return services;
        }
    }
}
