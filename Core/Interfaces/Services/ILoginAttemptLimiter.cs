// Core/Interfaces/Services/ILoginAttemptLimiter.cs
public interface ILoginAttemptLimiter
{
    Task<bool> IsLoginAllowedAsync(string ipAddress);
    Task RecordFailedAttemptAsync(string ipAddress);
    Task ResetAttemptsAsync(string ipAddress);
}