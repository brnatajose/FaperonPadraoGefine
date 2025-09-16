using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class ContaBancaria : BaseEntity
    {
        public string Descricao { get; set; }
        public TipoConta TipoConta { get; set; } 
        public string Banco { get; set; }
        public string Agencia { get; set; }
        public string NumeroConta { get; set; }
        public Guid SindicatoId { get; set; } 
        public Sindicato? Sindicato { get; set; } 

        public IList<Transacao>? Transacoes { get; set; }
    }
}
