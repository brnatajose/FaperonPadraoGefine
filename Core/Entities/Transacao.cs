using Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Transacao : BaseEntity
    {
        public string? NumeroDocumento { get; set; }
        public FormaPagamento FormaPagamento { get; set; }
        public string? Descricao { get; set; }
        public DateTime? DataPagamento { get; set; }
        public decimal Valor { get; set; }
        public string? Observacoes { get; set; }
        public Guid CodigoSindicato { get; set; }
        public Sindicato? Sindicato { get; set; }

        public TipoTransacao Tipo { get; set; }

        public string? ParteRelacionada { get; set; }

        public Guid ContaBancariaId { get; set; }
        public ContaBancaria? ContaBancaria { get; set; }

        public string? DestinoRecurso { get; set; }

    }
}
