using System.ComponentModel.DataAnnotations;

namespace PlataformaEAD.Models.ViewModels;

/// <summary>
/// ViewModel para a tela de Login.
/// ViewModels são classes usadas APENAS para transportar dados entre View e Controller.
/// Elas não são salvas no banco de dados.
/// </summary>
public class LoginViewModel
{
    // Email: Campo para o usuário digitar seu email
    // [Required] = campo obrigatório no formulário HTML
    // [EmailAddress] = valida formato de email no lado do servidor
    // [Display] = define o label (rótulo) que aparece no formulário
    [Required(ErrorMessage = "O email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    // Senha: Campo para o usuário digitar sua senha
    // [DataType(DataType.Password)] = faz o input HTML ser type="password" (****)
    // Isso oculta os caracteres digitados
    [Required(ErrorMessage = "A senha é obrigatória")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Senha { get; set; } = string.Empty;

    // LembrarMe: Checkbox "Lembrar-me"
    // Se true, cria um cookie persistente que dura mais tempo
    // Se false, o cookie expira quando o navegador fecha
    [Display(Name = "Lembrar-me")]
    public bool LembrarMe { get; set; }
}
