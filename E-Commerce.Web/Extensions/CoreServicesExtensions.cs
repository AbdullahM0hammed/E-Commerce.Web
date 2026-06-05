using E_Commerce.Services;
using E_Commerce.Services_Abstraction;
using Jose;
using System.Reflection.Metadata;

namespace E_Commerce.Web.Extensions
{
    public static class CoreServicesExtensions
    {
        public static IServiceCollection AddCoreServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // AutoMapper
            services.AddAutoMapper(cfg => { }, typeof(AssemblyReference).Assembly);

            // Service Manager
            services.AddScoped<IServiceManager, ServiceManagerWithFactoryDelegate>();

            // Individual Services
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IBasketService, BasketService>();

            // Factory Delegates
            services.AddScoped<Func<IProductService>>(provider =>
                () => provider.GetRequiredService<IProductService>());

            services.AddScoped<Func<IAuthenticationService>>(provider =>
                () => provider.GetRequiredService<IAuthenticationService>());

            services.AddScoped<Func<IBasketService>>(provider =>
                () => provider.GetRequiredService<IBasketService>());

            services.AddScoped<Func<IOrderService>>(provider =>
                () => provider.GetRequiredService<IOrderService>());

            services.AddScoped<Func<IPaymentService>>(provider =>
                () => provider.GetRequiredService<IPaymentService>());

            // JWT Options
            services.Configure<JwtOptions>(
                configuration.GetSection(key: "JwtOptions")); // IOptions

            return services;
        }
    }
}
