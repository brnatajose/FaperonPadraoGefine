using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class Integrante : BaseEntity
    {
        public string Nome { get; set; }
        public CargoSindicato Cargo { get; set; }
        public DateTime DataNascimento { get; set; }
        public string CPF { get; set; }
        public string? InscricaoEstadual { get; set; }


        public Guid ChapaId { get; set; }
        public Chapa? Chapa { get; set; }

        public IList<Contato>? Contatos { get; set; } = [];

    }
}
