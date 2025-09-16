using Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Documento : BaseEntity
    {

        public string Numero { get; set; }
        public DateTime Data { get; set; } 
        public string Assunto { get; set; }
        public string Destinatario { get; set; }
        public string Responsavel { get; set; }
        public Guid? SindicatoId { get; set; }
        [ForeignKey("SindicatoId")]
        public Sindicato Sindicato { get; set; }
        public TipoDocumento Tipo { get; set; }
    }

   
}
