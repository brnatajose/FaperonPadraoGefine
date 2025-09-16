using Application.Contracts.Auth;
using Application.Services;
using Application.Services.Auth;
using Core.Enums;
using Core.Interfaces.Repositories;
using Core.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ILoginService, LoginService>();
        services.AddScoped<IAssociadoService, AssociadoService>();
        services.AddScoped<IRelatorioService, RelatorioService>();

        services.AddScoped<UserManagerService>();



        return services;
    }

    public static async Task InitializeApplicationDataAsync(this IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var roleName in Enum.GetNames(typeof(TipoUsuario)))
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }
}
