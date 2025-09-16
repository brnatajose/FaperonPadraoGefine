using Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace Web.ViewModels
{
    public class EditProfileViewModel
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [Display(Name = "Nome completo")]
        public string NomeCompleto { get; set; }

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        [Display(Name = "Telefone")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Nome de Usuário")]
        public string UserName { get; set; }

        public string? Sindicato { get; set; }
        public Guid? SindicatoId { get; set; }

    }

}
