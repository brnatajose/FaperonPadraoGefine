using Microsoft.AspNetCore.Http;
using Core.Interfaces.Services;
using System;
using System.Threading.Tasks;

namespace Web.Middleware
{
    public class AuthenticationAuditMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthenticationAuditMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, ILoginAuditService auditService)
        {
            // Registra tentativas de acesso a rotas autenticadas
            if (context.User.Identity.IsAuthenticated)
            {
                var user = context.User.Identity.Name;
                var ip = context.Connection.RemoteIpAddress?.ToString();
                var path = context.Request.Path;

                await auditService.RecordAccessAttemptAsync(
                    user,
                    ip,
                    path,
                    DateTime.Now);
            }

            await _next(context);
        }
    }

    public static class AuthenticationAuditMiddlewareExtensions
    {
        public static IApplicationBuilder UseAuthenticationAudit(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AuthenticationAuditMiddleware>();
        }
    }
}