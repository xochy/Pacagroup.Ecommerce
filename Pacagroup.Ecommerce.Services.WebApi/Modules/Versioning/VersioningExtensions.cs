using Asp.Versioning;

namespace Pacagroup.Ecommerce.Services.WebApi.Modules.Versioning
{
    public static class VersioningExtensions
    {
        public static IServiceCollection AddVersioning(this IServiceCollection services)
        {
            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;

                // Especificar cómo leer la versión
                options.ApiVersionReader = ApiVersionReader.Combine(
                    new UrlSegmentApiVersionReader()
                    //new QueryStringApiVersionReader("v"),
                    //new HeaderApiVersionReader("x-version")
                );
            })
            .AddApiExplorer(options =>
            {
                // Formato del nombre del grupo
                options.GroupNameFormat = "'v'VVV";

                // Sustituir la versión en la URL
                options.SubstituteApiVersionInUrl = true;

                //// Agregar versión por defecto
                //options.DefaultApiVersion = new ApiVersion(1, 0);

                //// Incluir todas las versiones disponibles
                //options.AssumeDefaultVersionWhenUnspecified = true;
            });

            return services;
        }
    }
}