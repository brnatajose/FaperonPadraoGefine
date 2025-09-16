using Application.Contracts.Auth;
using Application.Services;
using Infrastructure.Extensions;
using Core.Entities;
using Web.Middleware;
using Web.Extensions;
using FastReport.Data;


var builder = WebApplication.CreateBuilder(args);

// 1. Configurações básicas
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddCustomSecurityHeaders(builder.Configuration);

// 2. Configurações do Identity
FastReport.Utils.RegisteredObjects.AddConnection(typeof(MsSqlDataConnection));

// 2. Configura��es do Identity
builder.Services
    //.AddCustomDataProtection(builder.Configuration)
    .AddAuthenticationAuditing(builder.Configuration);

// 3. Configurações da Web
builder.Services.AddWebServices(builder.Configuration);

var app = builder.Build();

// Middleware de tratamento de erros global DEVE vir primeiro
app.Use(async (context, next) =>
{
    try
    {
        // Captura a resposta para inspecionar os cookies
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await next();

        // Verifica os cookies sendo setados
        var setCookieHeaders = context.Response.Headers["Set-Cookie"];
        foreach (var cookieHeader in setCookieHeaders)
        {
            if (cookieHeader.Contains("Gefine.Auth"))
            {
                Console.WriteLine($"🔍 Cookie Gefine.Auth: {cookieHeader}");
                Console.WriteLine($"📏 Tamanho: {cookieHeader.Length} caracteres");

                if (cookieHeader.Length > 2000)
                {
                    Console.WriteLine("⚠️  COOKIE MUITO GRANDE - POSSÍVEL CHUNKING");
                }
            }
        }

        responseBody.Seek(0, SeekOrigin.Begin);
        await responseBody.CopyToAsync(originalBodyStream);
    }
    catch (Exception ex)
    {
        // Log do erro (você pode adicionar logging aqui)
        context.Response.Redirect("/Error/500");
    }
});

// Configuração do pipeline de middlewares
app.UseWebServices();

// Middleware customizado de auditoria de autenticação
app.UseAuthenticationAudit();

// Inicialização dos dados da aplicação
using (var scope = app.Services.CreateScope())
{
    var serviceProvider = scope.ServiceProvider;
    await serviceProvider.InitializeApplicationDataAsync();
}

app.Run();