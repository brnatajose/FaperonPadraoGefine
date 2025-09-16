using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels
{
    public class ProdutoViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "O nome do produto é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "Informação Adicional")]
        [StringLength(255, ErrorMessage = "A informação adicional deve ter no máximo 255 caracteres.")]
        public string InformacaoAdicional { get; set; } = string.Empty;

        // IDs das propriedades rurais selecionadas no formulário
        [Display(Name = "Propriedades Rurais")]
        public List<Guid> PropriedadeRuralIds { get; set; } = new();
    }
}
