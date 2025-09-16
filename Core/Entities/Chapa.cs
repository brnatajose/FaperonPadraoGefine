using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class Chapa : BaseEntity
    {
        public string NomeChapa { get; set; }
        public DateTime? DataEleicao { get; set; }
        public DateTime? DataPosse { get; set; }
        public DateTime? InicioMandato { get; set; }
        public DateTime? FimMandato { get; set; }

        public Guid SindicatoId { get; set; }
        public Sindicato? Sindicato { get; set; }


        public IList<Integrante>? Integrantes { get; set; } = [];


    }
}
