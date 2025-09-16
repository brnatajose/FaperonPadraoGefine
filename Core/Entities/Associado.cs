using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Associado : BaseEntity
    {

        public string? NumeroFiliacao { get; set; }
        public DateTime DataFiliação { get; set; }

        public string? Foto { get; set; }

        [Required]
        public string Nome { get; set; }

        public string Genero { get; set; }

        [DataType(DataType.Date)]
        public DateTime DataNascimento { get; set; }

        [Required]
        public string Cpf { get; set; }

        public string Rg { get; set; }

        public string Email { get; set; }

        public string OrgaoExpedidor { get; set; }

        public string Nacionalidade { get; set; }
        public string Naturalidade { get; set; }

        public string EstadoCivil { get; set; }

        public string FiliacaoPaterna { get; set; }
        public string FiliacaoMaterna { get; set; }

        public string Profissao { get; set; }

        public bool JaParticipouCapacitacoes { get; set; }
        public string? QuaisCapacitacoes { get; set; }

        public bool DesejaReceberEmail { get; set; }

        public StatusAssociado Status { get; set; }

        public Guid SindicatoId { get; set; }

        [ForeignKey("SindicatoId")]
        public Sindicato? Sindicato { get; set; }

        public Guid EnderecoId { get; set; }
        public Endereco Endereco { get; set; }

        public List<Contato>? Contatos { get; set; } = [];

        public List<PropriedadeRural>? Propriedades { get; set; } = [];
        public List<Dependente>? Dependentes { get; set; } = [];
       
    }

}
