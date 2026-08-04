using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Application.Abstractions.Identity;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Common.Settings;
using TaskManagement.Domain.Entities.Projects.Events;
using TaskManagement.Domain.Repositories;
using TaskManagement.Infrastructure.Common;
using TaskManagement.Infrastructure.EventsHandler.Project;
using TaskManagement.Infrastructure.Identity;
using TaskManagement.Infrastructure.Persistence.Context;
using TaskManagement.Infrastructure.Persistence.Interceptors;
using TaskManagement.Infrastructure.Persistence.Seeding;
using TaskManagement.Infrastructure.Repositories;

namespace TaskManagement.Infrastructure.Extensions
{
    public static class DependencyInjections
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services,
            IConfiguration config)
        {
            services.AddScoped<AuditInterceptor>();
            services.AddScoped<SoftDeleteInterceptor>();


            services.AddDbContext<AppDbContext>((sp, options) =>
            {
                options.UseSqlServer(config.GetConnectionString("DefaultConnection"), sql =>
                sql.MigrationsHistoryTable("__ApplicationMigrationTable")).EnableSensitiveDataLogging(); ;
                options.AddInterceptors(
      sp.GetRequiredService<AuditInterceptor>(),
      sp.GetRequiredService<SoftDeleteInterceptor>());
            });

            services.AddDbContext<IdentityAppDbContext>(options =>
            {
                options.UseSqlServer(config.GetConnectionString("DefaultConnection"), sql =>
                 sql.MigrationsHistoryTable("__IdentityMigrationTable"))
                .EnableSensitiveDataLogging();
            });


            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IDataSeeder, ProjectSeeder>();
            services.AddScoped<RoleSeeder>();
            services.AddScoped<ApplicationUserSeeder>();
            services.AddScoped<IAccessTokenService, AccessTokenService>();
            services.AddScoped<DataBaseSeeding>();
            services.AddScoped<IProjectRepository, ProjectRepository>();
            services.AddScoped<IDomainEventHandler<ProjectCreated>,ProjectCreatedHandler>();
            services.AddScoped<IDomainEventHandler<ProjectActivated>,ProjectActivationHandler>();
            services.AddScoped<IProjectRepository, ProjectRepository>();
            services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
            services.Configure<JwtSettings>(config.GetSection(JwtSettings.SectionName));

            return services;
        }
    }
}
