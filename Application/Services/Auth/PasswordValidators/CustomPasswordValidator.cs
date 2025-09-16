using Core.Entities;
using Microsoft.AspNetCore.Identity;

public class CustomPasswordValidator : PasswordValidator<Usuario>
{
    public override async Task<IdentityResult> ValidateAsync(
        UserManager<Usuario> manager,
        Usuario user,
        string password)
    {
        var result = await base.ValidateAsync(manager, user, password);
        var errors = result.Succeeded ? new List<IdentityError>() : result.Errors.ToList();

        // Validações customizadas aqui

        return errors.Count == 0
            ? IdentityResult.Success
            : IdentityResult.Failed(errors.ToArray());
    }
}