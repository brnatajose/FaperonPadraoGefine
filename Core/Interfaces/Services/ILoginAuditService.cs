using System;
using System.Threading.Tasks;

namespace Core.Interfaces.Services
{
    public interface ILoginAuditService
    {
        Task RecordLoginAsync(string username, string ipAddress, string provider, bool success);
        Task RecordAccessAttemptAsync(string username, string ipAddress, string path, DateTime timestamp);
        Task RecordLogoutAsync(string username, DateTime timestamp);
    }
}