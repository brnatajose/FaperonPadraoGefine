using Core.Entities;
using System;
using System.ComponentModel.DataAnnotations;

namespace Core.Models
{
    public class NotFoundException
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Nome do Arquivo")]
        public string Nome { get; set; }

        [Required]
        public Guid CategoriaId { get; set; }

        [Display(Name = "Categoria")]
        public CategoriaArquivo Categoria { get; set; }

        [Required]
        [Display(Name = "Data de Envio")]
        public DateTime DataEnvio { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Cadastrado Por")]
        public string CadastradoPor { get; set; }

        [Required]
        [Display(Name = "Caminho do Arquivo")]
        public string CaminhoArquivo { get; set; }

        // Opcional: se você quiser armazenar o arquivo em base64 ou como byte array
        // public byte[] ConteudoArquivo { get; set; }
    }
}
