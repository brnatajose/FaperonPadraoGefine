// Infrastructure/Extensions/SecurityHeadersExtensions.cs
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;

namespace Infrastructure.Extensions
{
    public static class SecurityHeadersExtensions
    {
        public static IServiceCollection AddCustomSecurityHeaders(this IServiceCollection services, IConfiguration configuration)
        {
            // Configurações que podem ser lidas do appsettings.json
            var securitySettings = configuration.GetSection("SecurityHeadersSettings");

            services.Configure<SecurityHeadersSettings>(securitySettings);

            return services;
        }

        public static IApplicationBuilder UseCustomSecurityHeaders(this IApplicationBuilder app)
        {
            var settings = app.ApplicationServices.GetService<IOptions<SecurityHeadersSettings>>()?.Value
                ?? new SecurityHeadersSettings();

            return app.Use(async (context, next) =>
            {
                var headers = context.Response.Headers;

                // Headers básicos de segurança (só adiciona se não existir)
                headers.TryAdd("X-Content-Type-Options", "nosniff");
                headers.TryAdd("X-Frame-Options", settings.XFrameOptions ?? "DENY");
                headers.TryAdd("X-XSS-Protection", "1; mode=block");
                headers.TryAdd("Referrer-Policy", settings.ReferrerPolicy ?? "strict-origin-when-cross-origin");

                // Content Security Policy (CSP) - só adiciona se não existir e não for vazio
                if (!string.IsNullOrEmpty(settings.ContentSecurityPolicy) && !headers.ContainsKey("Content-Security-Policy"))
                {
                    headers.Add("Content-Security-Policy", settings.ContentSecurityPolicy);
                }

                // Permissions Policy - só adiciona se não existir e não for vazio
                if (!string.IsNullOrEmpty(settings.PermissionsPolicy) && !headers.ContainsKey("Permissions-Policy"))
                {
                    headers.Add("Permissions-Policy", settings.PermissionsPolicy);
                }

                // HTTP Strict Transport Security (HSTS) - só adiciona se não existir e estiver habilitado
                if (settings.EnableHsts && !headers.ContainsKey("Strict-Transport-Security"))
                {
                    headers.Add("Strict-Transport-Security",
                        $"max-age={settings.HstsMaxAge}; includeSubDomains");
                }

                await next();
            });
        }
    }

    public class SecurityHeadersSettings
    {
        public string XFrameOptions { get; set; } = "DENY";
        public string ReferrerPolicy { get; set; } = "strict-origin-when-cross-origin";
        public string ContentSecurityPolicy { get; set; } = "default-src 'self'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; font-src 'self'; connect-src 'self'; frame-ancestors 'none'; form-action 'self'";
        public string PermissionsPolicy { get; set; } = "geolocation=(), microphone=(), camera=()";
        public bool EnableHsts { get; set; } = true;
        public int HstsMaxAge { get; set; } = 63072000; // 2 anos em segundos
    }
}