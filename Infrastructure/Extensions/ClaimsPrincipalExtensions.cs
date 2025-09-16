using System.Security.Claims;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetSindicatoId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirst("SindicatoId");
        if (claim == null || !Guid.TryParse(claim.Value, out var id))
        {
            throw new InvalidOperationException("SindicatoId não encontrado nos claims do usuário");
        }
        return id;
    }
}