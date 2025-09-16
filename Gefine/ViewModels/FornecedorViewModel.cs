using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Core.Enums;

namespace Web.ViewModels
{
    public class FornecedorViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Segmento é obrigatório")]
        public string Segmento { get; set; } = string.Empty;

        public EnderecoViewModel Endereco { get; set; } = new EnderecoViewModel();
        public List<ContatoViewModel> Contatos { get; set; } = new List<ContatoViewModel>();

        public string? Observacoes { get; set; }
    }
}