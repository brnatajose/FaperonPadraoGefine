using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using FastReport.Data;
using Microsoft.AspNetCore.Http;

namespace Web.Extensions
{
    public static class WebServiceExtensions
    {
        private const string SessionCookieName = "Gefine.Session";
        private const string AuthCookieName = "Gefine.Auth";
        private const string CorsPolicyName = "GefinePolicy";

        public static IServiceCollection AddWebServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllersWithViews();

            // Configuração essencial para Session
            var sessionTimeout = Math.Max(1, configuration.GetValue<int>("Application:SessionTimeoutMinutes"));
            ConfigureSession(services, sessionTimeout);

            // Configuração de autenticação - ESCOLHA APENAS UMA DAS OPÇÕES ABAIXO
            ConfigureAuthenticationOption(services, configuration);

            // CORS configurado especificamente para seu domínio
            ConfigureCors(services, configuration);

            return services;
        }

        public static IApplicationBuilder UseWebServices(this IApplicationBuilder app)
        {
            var environment = app.ApplicationServices.GetRequiredService<IWebHostEnvironment>();

            ConfigureExceptionHandling(app, environment);

            // Ordem CRÍTICA dos middlewares:
            app.UseStaticFiles();
            app.UseRouting();
            app.UseCors(CorsPolicyName);
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });

            return app;
        }

        private static void ConfigureSession(IServiceCollection services, int sessionTimeout)
        {
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(sessionTimeout);
                options.Cookie.Name = SessionCookieName;
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.Path = "/";
            });
        }

        // OPÇÃO 1: Usando ConfigureApplicationCookie (Recomendado)
        private static void ConfigureAuthenticationOption(IServiceCollection services, IConfiguration configuration)
        {


            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = new PathString(configuration["Application:LoginPath"] ?? "/Account/Login");
                options.AccessDeniedPath = new PathString("/Account/AccessDenied");
                options.LogoutPath = new PathString("/Account/Logout");

                options.Cookie.Name = AuthCookieName;
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = CookieSecurePolicy.None;
                options.Cookie.Path = "/";

                options.SlidingExpiration = true;
                options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
            });
        }


        private static void ConfigureCors(IServiceCollection services, IConfiguration configuration)
        {
            var allowedOrigins = configuration["AllowedOrigins"];
            if (!string.IsNullOrEmpty(allowedOrigins))
            {
                services.AddCors(options =>
                {
                    options.AddPolicy(CorsPolicyName, builder =>
                    {
                        builder.WithOrigins(allowedOrigins.Split(',', StringSplitOptions.RemoveEmptyEntries))
                               .AllowAnyHeader()
                               .AllowAnyMethod()
                               .AllowCredentials();
                    });
                });
            }
        }

        private static void ConfigureExceptionHandling(IApplicationBuilder app, IWebHostEnvironment environment)
        {
            if (environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                app.UseStatusCodePagesWithReExecute("/Error/{0}");
            }
        }
    }

    // Health Check customizado otimizado
    public class ExampleHealthCheck : IHealthCheck
    {
        private static readonly Task<HealthCheckResult> HealthyResult =
            Task.FromResult(HealthCheckResult.Healthy("O serviço está respondendo normalmente"));

        private static readonly Task<HealthCheckResult> UnhealthyResult =
            Task.FromResult(HealthCheckResult.Unhealthy("O serviço está com problemas"));

        public Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var isHealthy = CheckServiceHealth();
                return isHealthy ? HealthyResult : UnhealthyResult;
            }
            catch (Exception ex)
            {
                return Task.FromResult(
                    HealthCheckResult.Unhealthy("Falha na verificação do serviço", ex));
            }
        }

        private bool CheckServiceHealth()
        {
            return true;
        }
    }
}
