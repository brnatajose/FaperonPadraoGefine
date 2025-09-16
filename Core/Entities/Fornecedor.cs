using Core.Enums;
using Core.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Fornecedor : BaseEntity, IHasSindicato
    {

        public string Nome { get; set; }
        public string Segmento { get; set; }

        public Guid EnderecoId { get; set; }
        public Endereco Endereco { get; set; } 

        public string Observacoes { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.Now;

        [Required]
        public Guid SindicatoId { get; set; }

        [ForeignKey("SindicatoId")]
        public Sindicato Sindicato { get; set; }

        public IList<Contato>? Contatos { get; set; } = [];

    }
}
