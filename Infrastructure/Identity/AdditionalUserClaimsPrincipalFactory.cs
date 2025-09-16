// Infrastructure/Identity/AdditionalUserClaimsPrincipalFactory.cs
using Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;

public class AdditionalUserClaimsPrincipalFactory :
    UserClaimsPrincipalFactory<Usuario, IdentityRole>
{
    public AdditionalUserClaimsPrincipalFactory(
        UserManager<Usuario> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<IdentityOptions> options)
        : base(userManager, roleManager, options)
    {
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(Usuario user)
    {
        var identity = await base.GenerateClaimsAsync(user);

        // Adiciona claims customizados
        identity.AddClaim(new Claim("FullName", $"{user.NomeCompleto}"));
        identity.AddClaim(new Claim("IsActive", user.ToString()));

        // Adiciona claims de roles
        var roles = await UserManager.GetRolesAsync(user);
        foreach (var role in roles)
        {
            identity.AddClaim(new Claim(ClaimTypes.Role, role));
        }

        return identity;
    }
}