using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class Evento : BaseEntity
    {
        public string NomeEvento { get; set; } 
        public TipoEvento TipoEvento { get; set; } 
        public DateTime? DataInicio { get; set; } 
        public DateTime? DataFim { get; set; } 
        public string? LocalRealizacao { get; set; }
        public string? Responsavel { get; set; } 
        public string? Observacoes { get; set; }

        public Guid SindicatoId { get; set; }
        public Sindicato? Sindicato { get; set; }

    }
}
