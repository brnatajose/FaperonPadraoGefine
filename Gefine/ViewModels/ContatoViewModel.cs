using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Core.Enums;

namespace Web.ViewModels
{
    public class ContatoViewModel
    {
        public Guid Id { get; set; }
        public TipoContato Tipo { get; set; }
        public string Valor { get; set; }
        public string Descricao { get; set; }
    }
}