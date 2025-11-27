using System.ComponentModel.DataAnnotations;

namespace PlataformaEAD.Models.ViewModels;

/// <summary>
/// ViewModel para a página de perfil do usuário
/// </summary>
public class PerfilViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome completo é obrigatório")]
    [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres")]
    [Display(Name = "Nome Completo")]
    public string NomeCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "O email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Data de Criação")]
    public DateTime DataCriacao { get; set; }

    [Display(Name = "Conta Ativa")]
    public bool Ativo { get; set; }
}

/// <summary>
/// ViewModel para alteração de senha
/// </summary>
public class AlterarSenhaViewModel
{
    [Required(ErrorMessage = "A senha atual é obrigatória")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha Atual")]
    public string SenhaAtual { get; set; } = string.Empty;

    [Required(ErrorMessage = "A nova senha é obrigatória")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 100 caracteres")]
    [DataType(DataType.Password)]
    [Display(Name = "Nova Senha")]
    public string NovaSenha { get; set; } = string.Empty;

    [Required(ErrorMessage = "A confirmação da senha é obrigatória")]
    [DataType(DataType.Password)]
    [Compare("NovaSenha", ErrorMessage = "As senhas não conferem")]
    [Display(Name = "Confirmar Nova Senha")]
    public string ConfirmarNovaSenha { get; set; } = string.Empty;
}

/// <summary>
/// ViewModel para preferências/configurações do usuário
/// </summary>
public class PreferenciasViewModel
{
    [Display(Name = "Receber notificações por email")]
    public bool NotificacoesEmail { get; set; } = true;

    [Display(Name = "Notificações de novas matrículas")]
    public bool NotificacoesMatriculas { get; set; } = true;

    [Display(Name = "Notificações de conclusão de cursos")]
    public bool NotificacoesConclusoes { get; set; } = true;

    [Display(Name = "Relatórios semanais por email")]
    public bool RelatoriosSemanais { get; set; } = false;

    [Display(Name = "Tema")]
    public string Tema { get; set; } = "claro"; // claro, escuro, auto

    [Display(Name = "Idioma")]
    public string Idioma { get; set; } = "pt-BR";

    [Display(Name = "Itens por página")]
    [Range(10, 100)]
    public int ItensPorPagina { get; set; } = 20;
}
