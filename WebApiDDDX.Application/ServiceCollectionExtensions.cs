using Microsoft.Extensions.DependencyInjection;
using WebApiDDDX.Application.User;

namespace WebApiDDDX.Application;

public static class ServiceCollectionExtensions
{
    public static void RegisterApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
    }
}