using Ecommerce.Core.ServiceContracts;
using Ecommerce.Core.Services;
using Ecommerce.Core.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.Core
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCore(this IServiceCollection services)
        {
            // Register core services here, e.g. domain services, application services, etc.
            services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
            services.AddTransient<IUsersService, UsersService>();
            return services;
        }
    }
}
