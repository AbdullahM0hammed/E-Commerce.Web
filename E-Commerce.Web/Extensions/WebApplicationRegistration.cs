using E_Commerce.Domain.Contracts;
using E_Commerce.Persistence.Data.Dbcontexts;
using E_Commerce.Persistence.IdentityData.DbContexts;
using E_Commerce.Web.Factories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Web.Extensions
{
    public static class WebApplicationRegistration
    {
        public static IServiceCollection AddWebApiServices(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddControllers();

            var frontUrl = configuration.GetSection("URLs")["FrontUrl"];

            services.AddCors(options =>
            {
                // URL ==> URL PROJECT ANGULAR [CLIENT]
                // HEADERS, METHODS [GET, POST]
                options.AddPolicy("CorsPolicy", builder =>
                {
                    builder
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .WithOrigins(frontUrl!);
                });
            });

            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen();

            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory =
                    ApiResponseFactory.GenerateApiValidationResponse;
            });

            return services;
        }
        public static async Task< WebApplication> MigrateDatabaseAsync(this WebApplication app)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var dbContextService = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            var pendingMigrations = await dbContextService.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
                await dbContextService.Database.MigrateAsync();
            return app;
        }
        // Migrate Identity Database
        public static async Task<WebApplication> MigrateIdentityDatabase(this WebApplication app)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var dbContextService = scope.ServiceProvider.GetRequiredService<StoreIdentityDbContext>();
            var pendingMigrations = await dbContextService.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
                await dbContextService.Database.MigrateAsync();
            return app;
        }
        public static async Task<WebApplication> SeedDatabaseAsync(this WebApplication app)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var DataInitializerService = scope.ServiceProvider
                .GetRequiredKeyedService<IDataInitiatizer>(serviceKey: "Default");
            await DataInitializerService.InitializeAsync();
            return app;
        }
        public static async Task<WebApplication> SeedIdentityDatabaseAsync(this WebApplication app)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var DataInitializerService = scope.ServiceProvider
                .GetRequiredKeyedService<IDataInitiatizer>(serviceKey: "Identity");
            await DataInitializerService.InitializeAsync();
            return app;
        }
    }
}