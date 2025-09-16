using Application.Contracts.Auth;
using Application.DTOs.Auth;
using Core.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.Services.Auth;

public class LoginService : ILoginService
{
    private readonly UserManager<Usuario> _userManager;
    private readonly SignInManager<Usuario> _signInManager;

    public LoginService(UserManager<Usuario> userManager, SignInManager<Usuario> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
            throw new UnauthorizedAccessException("Usuário ou senha inválidos.");

        var result = await _signInManager.PasswordSignInAsync(user, request.Password, false, lockoutOnFailure: false);

        if (!result.Succeeded)
            throw new UnauthorizedAccessException("Usuário ou senha inválidos.");

        // Exemplo de retorno básico com dados essenciais
        return new LoginResponse
        {
            Email = user.Email,
            NomeCompleto = user.NomeCompleto,
            Claims = (await _userManager.GetClaimsAsync(user))
        .ToDictionary(c => c.Type, c => c.Value),
            Roles = (await _userManager.GetRolesAsync(user)).ToList()
        };

    }
}
