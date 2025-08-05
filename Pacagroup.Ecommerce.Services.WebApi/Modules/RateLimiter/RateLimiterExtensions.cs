using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace Pacagroup.Ecommerce.Services.WebApi.Modules.RateLimiter
{
    public static class RateLimiterExtensions
    {
        public static IServiceCollection AddRateLimiter(this IServiceCollection services, IConfiguration configuration)
        {
            var fixedWindowPolicy = "fixedWindow";
            services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter(policyName: fixedWindowPolicy, builder =>
                {
                    builder.PermitLimit = int.Parse(configuration["RateLimiting:PermitLimit"]); // Number of requests allowed
                    builder.Window = TimeSpan.FromSeconds(int.Parse(configuration["RateLimiting:Window"])); // Time window for the limit
                    builder.QueueProcessingOrder = QueueProcessingOrder.OldestFirst; // Process oldest requests first
                    builder.QueueLimit = int.Parse(configuration["RateLimiting:QueueLimit"]); // Maximum number of requests in the queue
                });
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests; // Status code for rejected requests
            });

            return services;
        }
    }
}
