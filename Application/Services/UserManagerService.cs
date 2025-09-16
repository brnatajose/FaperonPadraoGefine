using Core.Entities;
using Core.Enums;
using Microsoft.AspNetCore.Identity;

public class UserManagerService
{
    private readonly UserManager<Usuario> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UserManagerService(
        UserManager<Usuario> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task EnsureRolesCreated()
    {
        foreach (TipoUsuario tipo in Enum.GetValues(typeof(TipoUsuario)))
        {
            var roleName = tipo.ToRoleName();
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }

    public async Task UpdateUserRoleAsync(Usuario user, TipoUsuario novoTipo)
    {
        // Remove todas as roles atuais
        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);

        // Adiciona a nova role baseada no TipoUsuario
        await _userManager.AddToRoleAsync(user, novoTipo.ToRoleName());
    }

    public async Task<TipoUsuario> GetUserTipoAsync(Usuario user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var primaryRole = roles.FirstOrDefault(); // Assume um usuário tem apenas uma role principal
        return primaryRole?.ToTipoUsuario() ?? TipoUsuario.Colaborador;
    }
}