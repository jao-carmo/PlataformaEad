using System.ComponentModel.DataAnnotations;

namespace PlataformaEAD.Models.ViewModels;

/// <summary>
/// ViewModel para a tela de Cadastro (Registro) de novo usuário.
/// Contém validações extras como confirmação de senha.
/// </summary>
public class RegistroViewModel
{
    // NomeCompleto: Campo para nome completo do novo usuário
    [Required(ErrorMessage = "O nome completo é obrigatório")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 150 caracteres")]
    [Display(Name = "Nome Completo")]
    public string NomeCompleto { get; set; } = string.Empty;

    // Email: Será usado como username para login
    [Required(ErrorMessage = "O email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    // Senha: Nova senha escolhida pelo usuário
    // [StringLength] com MinimumLength = força senha com mínimo de caracteres
    // Isso aumenta a segurança
    [Required(ErrorMessage = "A senha é obrigatória")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Senha { get; set; } = string.Empty;

    // ConfirmarSenha: Campo extra para o usuário digitar a senha novamente
    // [Compare] = valida se o valor é igual ao campo "Senha"
    // Isso previne erros de digitação ao criar senha
    [Required(ErrorMessage = "A confirmação de senha é obrigatória")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmar Senha")]
    [Compare("Senha", ErrorMessage = "As senhas não coincidem")]
    public string ConfirmarSenha { get; set; } = string.Empty;
}
