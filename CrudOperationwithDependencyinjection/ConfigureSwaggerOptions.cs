using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CrudOperationwithDependencyinjection
{
    /// <summary>
    /// Configures the Swagger generation options dynamically based on the API versions
    /// exposed by the application. This ensures that Swagger UI generates a document
    /// and endpoints for each individual API version (e.g., V1, V2).
    /// </summary>
    public class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
    {
        private readonly IApiVersionDescriptionProvider _provider;

        /// <summary>
        /// Constructor receives the IApiVersionDescriptionProvider via Dependency Injection.
        /// This provider is registered automatically by builder.Services.AddApiVersioning().AddApiExplorer().
        /// </summary>
        public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider)
        {
            _provider = provider;
        }

        /// <summary>
        /// Configure is called by the ASP.NET Core framework to dynamically configure Swagger options.
        /// </summary>
        public void Configure(SwaggerGenOptions options)
        {
            // Register a Swagger document for each discovered API version (e.g., 'v1', 'v2')
            foreach (var description in _provider.ApiVersionDescriptions)
            {
                options.SwaggerDoc(description.GroupName, CreateInfoForApiVersion(description));
            }
        }

        private static OpenApiInfo CreateInfoForApiVersion(ApiVersionDescription description)
        {
            var info = new OpenApiInfo()
            {
                Title = "User Management API",
                Version = description.ApiVersion.ToString(),
                Description = "A simple CRUD operations API configured with Repository/Service Pattern, Dependency Injection, and API Versioning.",
                Contact = new OpenApiContact { Name = "Web API Instructor" }
            };

            // If the version is marked as deprecated, we append a warning to the description.
            if (description.IsDeprecated)
            {
                info.Description += " **[DEPRECATED] This API version has been deprecated. Please upgrade to the latest version.**";
            }

            return info;
        }
    }
}
