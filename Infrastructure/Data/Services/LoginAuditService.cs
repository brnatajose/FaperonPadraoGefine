using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Core.Entities;
using Core.Interfaces.Services;
using System;
using System.Threading.Tasks;

namespace Infrastructure.Services.Auth
{
    public class LoginAuditService : ILoginAuditService
    {
        private readonly ApplicationDbContext _context;

        public LoginAuditService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task RecordLoginAsync(string username, string ipAddress, string provider, bool success)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == username);
            if (user == null) return;

            await _context.LoginAudits.AddAsync(new LoginAudit
            {
                UserId = user.Id,
                Action = "Login",
                IpAddress = ipAddress,
                Provider = provider,
                Success = success,
                Timestamp = DateTime.Now,
                UserAgent = "WebApp" 
            });

            await _context.SaveChangesAsync();
        }

        public async Task RecordAccessAttemptAsync(string username, string ipAddress, string path, DateTime timestamp)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == username);
            if (user == null) return;

            await _context.LoginAudits.AddAsync(new LoginAudit
            {
                UserId = user.Id,
                Action = $"Access: {path}",
                IpAddress = ipAddress,
                Success = true,
                Provider = "System",
                Timestamp = timestamp
            });

            await _context.SaveChangesAsync();
        }

        public async Task RecordLogoutAsync(string username, DateTime timestamp)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == username);
            if (user == null) return;

            await _context.LoginAudits.AddAsync(new LoginAudit
            {
                UserId = user.Id,
                Action = "Logout",
                Timestamp = timestamp,
                Provider = "System",
                Success = true
            });

            await _context.SaveChangesAsync();
        }
    }
}