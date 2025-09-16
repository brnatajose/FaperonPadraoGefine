using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Produto : BaseEntity
    {
        public string Nome{ get; set; }
        public string? InformacaoAdicional { get; set; }

        public Guid? SindicatoId { get; set; }

        [ForeignKey("SindicatoId")]
        public Sindicato? Sindicato { get; set; }

        public IList<PropriedadeProduto> PropriedadesRurais { get; set; } = [];

    }
}
