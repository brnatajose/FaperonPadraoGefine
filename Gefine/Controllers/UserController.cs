using Core.Entities;
using Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Web.ViewModels;

namespace Web.Controllers {
    [Authorize(Policy = "AdminOrFaperon")]

    public class UserController : Controller
{
    private readonly UserManagerService _userManagerService;
    private readonly UserManager<Usuario> _userManager;

    public UserController(
        UserManagerService userManagerService,
        UserManager<Usuario> userManager)
    {
        _userManagerService = userManagerService;
        _userManager = userManager;
    }

    public async Task CreateUserAsync(Usuario user, string password, TipoUsuario tipoUsuario)
    {
        // Cria o usuário
        var result = await _userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            // Atribui a role correspondente ao TipoUsuario
            await _userManager.AddToRoleAsync(user, tipoUsuario.ToString());
        }
    }

    public async Task UpdateUserRoleAsync(string userId, TipoUsuario novoTipo)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return;

        // Remove todas as roles atuais
        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);

        // Adiciona a nova role
        await _userManager.AddToRoleAsync(user, novoTipo.ToString());
    }
}
}