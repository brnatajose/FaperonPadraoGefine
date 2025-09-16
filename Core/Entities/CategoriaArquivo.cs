using Core.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class CategoriaArquivo : BaseEntity
    {

        [Required]
        [StringLength(100)]
        [Display(Name = "Nome da Categoria")]
        public string Nome { get; set; }

        [StringLength(255)]
        [Display(Name = "Descrição")]
        public string? Descricao { get; set; }

        public ICollection<Documento>? Arquivos { get; set; }

    }
}
