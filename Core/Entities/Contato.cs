using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class Contato : BaseEntity
    {

        public string? Descricao { get; set; }

        public TipoContato Tipo { get; set; }

        [Required]
        [MaxLength(100)]
        public string Valor { get; set; }

        public IList<Contato>? Contatos { get; set; } = [];

        public Guid? SindicatoId { get; set; }

        public Sindicato? Sindicato { get; set; }

        public Guid? AssociadoId { get; set; }

        public Associado? Associado { get; set; }

        public Guid? FornecedorId { get; set; }

        public Fornecedor? Fornecedor { get; set; }

        public Guid? IntegranteId { get; set; }

        public Integrante? Integrante { get; set; }

        public Guid? EntidadeId { get; set; }

        public TipoEntidade? TipoEntidade { get; set; }
    }
}
