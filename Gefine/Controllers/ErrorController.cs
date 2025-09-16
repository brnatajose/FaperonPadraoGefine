using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

[AllowAnonymous]
public class ErrorController : Controller
{
    private readonly ILogger<ErrorController> _logger;
    private readonly IWebHostEnvironment _env;

    public ErrorController(ILogger<ErrorController> logger, IWebHostEnvironment env)
    {
        _logger = logger;
        _env = env;
    }

    [Route("Error/{statusCode}")]
    public IActionResult HttpStatusCodeHandler(int statusCode)
    {
        var statusCodeData = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();

        _logger.LogWarning($"Erro {statusCode} ocorrido. Caminho: {statusCodeData?.OriginalPath}");

        var viewName = statusCode switch
        {
            400 => "400",
            401 => "AccessDenied",
            403 => "AccessDenied",
            404 => "404",
            500 => "500",
            _ => "Error"
        };

        return View(viewName);
    }

    [Route("Error")]
    public IActionResult Error()
    {
        var exceptionDetails = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

        _logger.LogError($"Exceção não tratada: {exceptionDetails.Error}");

        if (_env.IsDevelopment())
        {
            ViewBag.ErrorDetails = new
            {
                Message = exceptionDetails.Error.Message,
                Path = exceptionDetails.Path,
                StackTrace = exceptionDetails.Error.StackTrace
            };
        }

        return View("500");
    }
}