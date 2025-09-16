using Microsoft.Extensions.Diagnostics.HealthChecks;

public class ResilientHealthCheck : IHealthCheck
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ResilientHealthCheck> _logger;

    public ResilientHealthCheck(IHttpClientFactory httpClientFactory, ILogger<ResilientHealthCheck> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("HealthCheck");
            var response = await client.GetAsync("health", cancellationToken);

            return response.IsSuccessStatusCode
                ? HealthCheckResult.Healthy("Serviço está respondendo")
                : HealthCheckResult.Degraded($"Serviço retornou: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Falha no health check");
            return HealthCheckResult.Unhealthy("Falha na comunicação com o serviço", ex);
        }
    }
}