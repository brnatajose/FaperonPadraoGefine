using Application.DTOs.Auth;

namespace Application.Contracts.Auth { 

public interface ILoginService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
}
}
