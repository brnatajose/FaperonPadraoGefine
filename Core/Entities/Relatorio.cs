using Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Relatorio : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string Nome { get; set; }

        [StringLength(500)]
        public string Descricao { get; set; }

        [Required]
        public List<string> Colunas { get; set; } = new List<string>();

        public Dictionary<string, string> Filtros { get; set; } = new Dictionary<string, string>();

        public string OrdenarPor { get; set; }

        public bool InverterLista { get; set; }

        [Required]
        public FormatoRelatorio Formato { get; set; }

        public string UsuarioCriacao { get; set; }
    }

    public enum FormatoRelatorio
    {
        [Display(Name = "Excel")]
        Excel,
        [Display(Name = "PDF")]
        Pdf,
        [Display(Name = "CSV")]
        Csv,
        [Display(Name = "JSON")]
        Json
    }
}