using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class Colaborador : BaseEntity
    {
        public string Foto { get; set; }
        public string Nome { get; set; }
        public string Funcao { get; set; }
        public DateTime DataAdmissao { get; set; }
        public DateTime DataNascimento { get; set; }
        public string CPF { get; set; }
        public string RG { get; set; }
        public string OrgaoEmissor { get; set; }
        public string Profissao { get; set; }

        public string Naturalidade { get; set; }

        public Guid EnderecoId { get; set; }
        public Endereco Endereco { get; set; }

        public Guid SindicatoId { get; set; } 
        public Sindicato Sindicato { get; set; } 

    }
}
