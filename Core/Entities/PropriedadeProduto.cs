using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class PropriedadeProduto : BaseEntity
    {

        [Required]
        public Guid PropriedadeRuralId { get; set; }

        [Required]
        public Guid ProdutoId { get; set; }

        [Required]
        [Display(Name = "Quantidade de Hectares")]
        public double QuantidadeDeHectares { get; set; }

        [ForeignKey(nameof(PropriedadeRuralId))]
        public PropriedadeRural? PropriedadeRural { get; set; }

        [ForeignKey(nameof(ProdutoId))]
        public Produto? Produto { get; set; }
    }
}
