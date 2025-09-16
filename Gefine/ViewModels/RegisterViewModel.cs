// Web/ViewModels/Account/RegisterViewModel.cs
using Core.Entities;
using Core.Enums;
using System.ComponentModel.DataAnnotations;

public class RegisterViewModel : Usuario
{
    [Required(ErrorMessage = "O email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email em formato inválido")]
    [Display(Name = "Email")]
    public string Email { get; set; }

    [Required(ErrorMessage = "A senha é obrigatória")]
    [StringLength(100, ErrorMessage = "A senha deve ter no mínimo {2} e no máximo {1} caracteres", MinimumLength = 8)]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Password { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Confirmar senha")]
    [Compare("Password", ErrorMessage = "As senhas não coincidem")]
    public string ConfirmPassword { get; set; }

    [Required(ErrorMessage = "O tipo de usuario é obrigatório")]
    public TipoUsuario TipoUsuario { get; set; }


    public Guid SindicatoId { get; set; }

}