using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using vhsuite.common.services.Keycloak;
using vhsuite.common.services.Keycloak.Models;
using vhsuite.common.services.Keycloak.Services;

namespace vhsuite.common.services.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddVHSuiteKeycloakIntegration(this IServiceCollection services, IConfiguration configuration)
        {
            var settings = new KeycloakSettings();
            configuration.GetSection("Keycloak").Bind(settings);

            services.AddSingleton(settings);
            services.AddHttpClient<IKeycloakService, KeycloakService>();

            return services;
        }
    }
}
