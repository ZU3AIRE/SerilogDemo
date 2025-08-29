using System;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            
            // Fix: Use AddAutoMapper with proper parameters
            services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());
            
            return services;
        }
    }
}
