using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Pacagroup.Ecommerce.Application.Test
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration(services =>
            {
                builder.ConfigureAppConfiguration(ConfigurationBuilder =>
                {
                    var integrationBuilder = new ConfigurationBuilder()
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                        .AddJsonFile("appsettings.Test.json", optional: true, reloadOnChange: true)
                        .AddEnvironmentVariables();

                    ConfigurationBuilder.AddConfiguration(integrationBuilder.Build());
                });
            });
        }
    }
}
