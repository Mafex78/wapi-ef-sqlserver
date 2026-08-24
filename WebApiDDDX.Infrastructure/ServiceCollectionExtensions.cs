using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application;
using WebApiDDDX.Application.User;
using WebApiDDDX.Infrastructure.DataAccess.User;

namespace WebApiDDDX.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static void RegisterInfrastructureServices(
        this IServiceCollection services,
        string defaultConnectionString)
    {
        services.AddDbContext<TestDbContext>(options =>
        {
            options
                .UseSqlServer(defaultConnectionString)
                .EnableSensitiveDataLogging();
        });
        
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<TestDbContext>());
    }
}