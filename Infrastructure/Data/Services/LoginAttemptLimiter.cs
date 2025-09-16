// Infrastructure/Services/Auth/LoginAttemptLimiter.cs
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Threading.Tasks;

public class LoginAttemptLimiter : ILoginAttemptLimiter
{
    private readonly IMemoryCache _cache;
    private const int MaxAttempts = 5;
    private const int BlockMinutes = 15;

    public LoginAttemptLimiter(IMemoryCache cache)
    {
        _cache = cache;
    }

    public Task<bool> IsLoginAllowedAsync(string ipAddress)
    {
        var cacheKey = GetCacheKey(ipAddress);
        var isBlocked = _cache.TryGetValue(cacheKey, out int attempts) && attempts >= MaxAttempts;
        return Task.FromResult(!isBlocked);
    }

    public Task RecordFailedAttemptAsync(string ipAddress)
    {
        var cacheKey = GetCacheKey(ipAddress);

        _cache.TryGetValue(cacheKey, out int attempts);
        attempts++;

        _cache.Set(cacheKey, attempts, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(BlockMinutes)
        });

        return Task.CompletedTask;
    }

    public Task ResetAttemptsAsync(string ipAddress)
    {
        var cacheKey = GetCacheKey(ipAddress);
        _cache.Remove(cacheKey);
        return Task.CompletedTask;
    }

    private static string GetCacheKey(string ipAddress) => $"LoginAttempts:{ipAddress}";
}