using Core.Interfaces.Services;
using Infrastructure.Services.Auth;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
public static class AuthenticationAuditingExtensions
{
    public static IServiceCollection AddAuthenticationAuditing(this IServiceCollection services, IConfiguration configuration)
    {
        // Registra o serviço de auditoria
        services.AddScoped<ILoginAuditService, LoginAuditService>();

        // Configura autenticação por cookie
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
            {
                // ✅ USAR NOME PADRÃO do Identity
                options.Cookie.Name = ".AspNetCore.Identity.Application";
                options.Cookie.Path = "/";
                options.Cookie.HttpOnly = true;

                // ✅ SameSite mais restritivo
                options.Cookie.SameSite = SameSiteMode.Strict;

                // ✅ SecurePolicy apropriado para ambiente
                options.Cookie.SecurePolicy = CookieSecurePolicy.None;


                options.SlidingExpiration = true;
                options.ExpireTimeSpan = TimeSpan.FromHours(2);
                options.LoginPath = configuration["Application:LoginPath"] ?? "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";

                // 🔥 IMPORTANTE: Prevenir loops de redirecionamento
                options.Events = new CookieAuthenticationEvents
                {
                    OnSignedIn = async context =>
                    {
                        var auditService = context.HttpContext.RequestServices
                            .GetRequiredService<ILoginAuditService>();

                        var user = context.Principal?.Identity?.Name ?? "Desconhecido";
                        var ip = context.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

                        await auditService.RecordLoginAsync(user, ip, "Cookie", true);
                    },

                    OnRedirectToLogin = context =>
                    {
                        // Prevenir loops de redirecionamento
                        if (context.Request.Path.StartsWithSegments("/Account/Login") ||
                            context.Request.Path.StartsWithSegments("/Account/AccessDenied"))
                        {
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            return Task.CompletedTask;
                        }
                        context.Response.Redirect(context.RedirectUri);
                        return Task.CompletedTask;
                    },

                    OnRedirectToAccessDenied = context =>
                    {
                        if (context.Request.Path.StartsWithSegments("/Account/AccessDenied"))
                        {
                            context.Response.StatusCode = StatusCodes.Status403Forbidden;
                            return Task.CompletedTask;
                        }
                        context.Response.Redirect(context.RedirectUri);
                        return Task.CompletedTask;
                    }
                };
            });

        return services;
    }
}