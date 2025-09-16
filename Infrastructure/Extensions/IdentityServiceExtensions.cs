// Infrastructure/Extensions/IdentityServiceExtensions.cs
using Core.Entities;
using Core.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Infrastructure.Extensions
{
    public static class IdentityServiceExtensions
    {
        public static IServiceCollection AddIdentityServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Configuração do Identity
            services.AddIdentity<Usuario, IdentityRole>(options =>
            {
                // Configurações de password
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;

                // Configurações de usuário
                options.User.RequireUniqueEmail = true;
                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

                // Configurações de lockout
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.MaxFailedAccessAttempts = 5;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders()
            .AddErrorDescriber<LocalizedIdentityErrorDescriber>(); // Opcional: para mensagens em português

            // Configuração de cookies
            //services.ConfigureApplicationCookie(options =>
            //{
            //    options.Cookie.HttpOnly = true;
            //    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
            //    options.LoginPath = "/Account/Login";
            //    options.AccessDeniedPath = "/Error/401";
            //    options.SlidingExpiration = true;
            //    options.Cookie.SameSite = SameSiteMode.Strict;
            //    options.Cookie.SecurePolicy = CookieSecurePolicy.None;
            //});

            // Configuração de autenticação externa (Google, Facebook, etc)
            //services.AddAuthentication()
            //    .AddGoogle(options =>
            //    {
            //        options.ClientId = configuration["Authentication:Google:ClientId"];
            //        options.ClientSecret = configuration["Authentication:Google:ClientSecret"];
            //    })
            //    .AddFacebook(options =>
            //    {
            //        options.AppId = configuration["Authentication:Facebook:AppId"];
            //        options.AppSecret = configuration["Authentication:Facebook:AppSecret"];
            //    });

            // Politicas de autorização
            services.AddAuthorization(options =>
            {
                // 1. Policies baseadas no enum TipoUsuario
                foreach (TipoUsuario tipo in Enum.GetValues(typeof(TipoUsuario)))
                {
                    options.AddPolicy($"Require{tipo}Role",
                        policy => policy.RequireRole(tipo.ToRoleName()));
                }

                // 2. Policies combinadas
                options.AddPolicy("AdminOrFaperon", policy =>
                    policy.RequireRole(
                        TipoUsuario.Admin.ToRoleName(),
                        TipoUsuario.Federacao.ToRoleName()));

                options.AddPolicy("Contador", policy =>
                    policy.RequireRole(
                        TipoUsuario.Contador.ToRoleName()));

                options.AddPolicy("PodeEditar", policy =>
                    policy.RequireRole(
                        TipoUsuario.Colaborador.ToRoleName(),
                        TipoUsuario.Federacao.ToRoleName(),
                        TipoUsuario.Admin.ToRoleName()));

                options.AddPolicy("PodeEditarFinanceiro", policy =>
                    policy.RequireRole(
                        TipoUsuario.Colaborador.ToRoleName(),
                        TipoUsuario.Federacao.ToRoleName(),
                        TipoUsuario.Admin.ToRoleName(),
                        TipoUsuario.Contador.ToRoleName()));

                // 3. Policies com nomes customizados (para compatibilidade)
                options.AddPolicy("RequireAdminRole",
                    policy => policy.RequireRole(TipoUsuario.Admin.ToRoleName()));

                // 4. Policies baseadas em claims
                options.AddPolicy("EditProductPolicy",
                    policy => policy.RequireClaim("EditProducts", "true"));

                // 5. Policies avançadas combinando roles e claims
                options.AddPolicy("AdvancedProductPolicy", policy =>
                {
                    policy.RequireRole(TipoUsuario.Admin.ToRoleName());
                    policy.RequireClaim("EditProducts", "true");
                    policy.RequireAssertion(context =>
                    {
                        var hour = DateTime.Now.Hour;
                        return hour >= 8 && hour <= 18; 
                    });
                });
            });

            return services;
        }
    }
}