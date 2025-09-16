using Microsoft.AspNetCore.Http;

public interface IUserSindicatoService
{
    Guid? GetSindicatoId();
}

public class UserSindicatoService : IUserSindicatoService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserSindicatoService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? GetSindicatoId()
    {
        var claim = _httpContextAccessor.HttpContext?.User.FindFirst("SindicatoId");
        return claim != null && Guid.TryParse(claim.Value, out var id) ? id : null;
    }
}