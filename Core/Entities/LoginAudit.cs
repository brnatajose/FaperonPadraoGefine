using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class LoginAudit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        [MaxLength(400)]
        public string Action { get; set; }

        [MaxLength(45)]
        public string IpAddress { get; set; } = "0.0.0.0"; // valor padrão se nulo

        [MaxLength(20)]
        public string Provider { get; set; } = "System"; // valor padrão se nulo

        public bool Success { get; set; }

        [MaxLength(200)]
        public string UserAgent { get; set; } = "WebApp"; // valor padrão se nulo

        public DateTime Timestamp { get; set; } = DateTime.Now;

        // Navegação
        public Usuario User { get; set; }
    }
}
