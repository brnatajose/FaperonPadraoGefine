using Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Sindicato : BaseEntity
    {

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(200, ErrorMessage = "O nome deve ter no máximo 200 caracteres.")]
        [Display(Name = "Nome do Sindicato")]
        public string Nome { get; set; }

        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        [StringLength(150)]
        public string Email { get; set; }

        [Required(ErrorMessage = "O CNPJ é obrigatório.")]
        [StringLength(18, MinimumLength = 14, ErrorMessage = "O CNPJ deve ter entre 14 e 18 caracteres.")]
        [Display(Name = "CNPJ")]
        public string CNPJ { get; set; }

        [Required]
        [Display(Name = "Endereço")]
        public Guid EnderecoId { get; set; }

        [ForeignKey(nameof(EnderecoId))]
        public Endereco Endereco { get; set; }

        [Required(ErrorMessage = "A data de fundação é obrigatória.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data de Fundação")]
        public DateTime DataFundacao { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data de Filiação à Federação")]
        public DateTime? DataFiliacaoFederacao { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data de Registro no MTE")]
        public DateTime? DataRegistroMTE { get; set; }

        [Display(Name = "Número de Registro no MTE")]
        [StringLength(50)]
        public string NumeroRegistroMTE { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data de Registro em Cartório")]
        public DateTime? DataRegistroCartorio { get; set; }

        [Display(Name = "Extensão da Base")]
        [StringLength(500)]
        public string ExtensaoBase { get; set; }

        [Display(Name = "Logo do Sindicato")]
        public string? Logo { get; set; }

        [Display(Name = "Chapa Eleita")]
        public Guid? ChapaId { get; set; }

        [ForeignKey(nameof(ChapaId))]
        public Chapa? ChapaEleita { get; set; }

        public ICollection<Associado>? Associados { get; set; } = [];
        public IList<Contato>? Contatos { get; set; } = [];
        public ICollection<ContaBancaria>? ContasBancarias { get; set; } = [];
        public ICollection<Colaborador>? Colaboradores { get; set; } = [];
        public ICollection<Transacao>? Transacoes { get; set; } = [];
        public ICollection<Evento>? Eventos { get; set; } = [];
        public ICollection<Chapa>? Chapas { get; set; } = [];
        public ICollection<Fornecedor>? Fornecedores { get; set; } = [];
        public ICollection<Produto>? Produtos { get; set; } = [];
        public ICollection<CategoriaArquivo>? CategoriaArquivos { get; set; } = [];

        public void Update(Sindicato updated)
        {
            if (updated == null) return;

            Nome = updated.Nome;
            Email = updated.Email;
            CNPJ = updated.CNPJ;
            DataFundacao = updated.DataFundacao;
            DataFiliacaoFederacao = updated.DataFiliacaoFederacao;
            DataRegistroMTE = updated.DataRegistroMTE;
            NumeroRegistroMTE = updated.NumeroRegistroMTE;
            DataRegistroCartorio = updated.DataRegistroCartorio;
            ExtensaoBase = updated.ExtensaoBase;
            Logo = updated.Logo;
        }
        

    }

}
