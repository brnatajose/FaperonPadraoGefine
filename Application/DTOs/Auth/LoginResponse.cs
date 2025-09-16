namespace Application.DTOs.Auth
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;

        public DateTime Expiration { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string NomeCompleto { get; set; } = string.Empty;

        public string TipoUsuario { get; set; } = string.Empty;

        public IEnumerable<string> Roles { get; set; } = Enumerable.Empty<string>();

        public IDictionary<string, string> Claims { get; set; } = new Dictionary<string, string>();
    }
}
