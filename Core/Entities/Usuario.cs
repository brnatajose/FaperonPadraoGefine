using Core.Enums;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Usuario : IdentityUser
    {
        public string NomeCompleto { get; set; }

        public Guid SindicatoId { get; set; }
        [ForeignKey("SindicatoId")]
        public Sindicato? Sindicato { get; set; }

        public TipoUsuario TipoUsuario { get; set; }


    }
}
