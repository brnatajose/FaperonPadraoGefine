using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class PropriedadeRural : BaseEntity
    {
        public string NomePropriedade { get; set; }
        public double QuantidadeHectares { get; set; }
        public string Municipio { get; set; }
        public string Ccir { get; set; }
        public string Matricula { get; set; }
        public string Comarca { get; set; }
        public string NumeroIncra { get; set; }
        public bool PossuiFuncionarios { get; set; }

        public Guid EnderecoId { get; set; }
        public Endereco? Endereco { get; set; }

        public Guid AssociadoId { get; set; }
        public Associado? Associado { get; set; }
        public IList<PropriedadeProduto> ProdutosCultivados { get; set; } = [];

    }
}
