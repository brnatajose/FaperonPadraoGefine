using Core.Entities;
using Core.Enums;
using Microsoft.AspNetCore.Identity;

public static class RoleExtensions
{
    public static string ToRoleString(this TipoUsuario tipo)
    {
        return tipo.ToString();
    }

    public static async Task<bool> IsInTipoUsuarioAsync(this UserManager<Usuario> userManager, Usuario user, TipoUsuario tipo)
    {
        return await userManager.IsInRoleAsync(user, tipo.ToRoleString());
    }
}