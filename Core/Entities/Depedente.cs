using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class Dependente : BaseEntity
    {
        public string Nome { get; set; }
        public RelacaoParental RelacaoParental { get; set; }
        public DateTime DataNascimento { get; set; }
        public bool TrabalhaNaPropriedade { get; set; }
        public Guid AssociadoId { get; set; } 
        public Associado? Associado { get; set; }

    }
}
