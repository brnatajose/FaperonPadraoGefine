// Infrastructure/Services/Auth/DbLoginAttemptLimiter.cs
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public class DbLoginAttemptLimiter : ILoginAttemptLimiter
{
    private readonly ApplicationDbContext _context;
    private const int MaxAttempts = 5;
    private const int BlockMinutes = 15;

    public DbLoginAttemptLimiter(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> IsLoginAllowedAsync(string ipAddress)
    {
        var cutoff = DateTime.Now.AddMinutes(-BlockMinutes);
        var attempts = await _context.LoginAttempts
            .CountAsync(a => a.IpAddress == ipAddress &&
                           a.AttemptTime > cutoff &&
                           !a.Succeeded);

        return attempts < MaxAttempts;
    }

    public async Task RecordFailedAttemptAsync(string ipAddress)
    {
        _context.LoginAttempts.Add(new LoginAttempt
        {
            IpAddress = ipAddress,
            AttemptTime = DateTime.Now,
            Succeeded = false
        });

        await _context.SaveChangesAsync();
    }

    public async Task ResetAttemptsAsync(string ipAddress)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"DELETE FROM LoginAttempts WHERE IpAddress = {ipAddress}");
    }
}