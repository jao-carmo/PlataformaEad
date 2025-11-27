using System.ComponentModel.DataAnnotations;

namespace PlataformaEAD.Models;

/// <summary>
/// Armazena preferências individuais de cada usuário
/// </summary>
public class PreferenciaUsuario
{
    public int Id { get; set; }

    [Required]
    public int UsuarioId { get; set; }

    // Notificações
    [Display(Name = "Notificações por Email")]
    public bool NotificacoesEmail { get; set; } = true;

    [Display(Name = "Notificações de Matrículas")]
    public bool NotificacoesMatriculas { get; set; } = true;

    [Display(Name = "Notificações de Conclusões")]
    public bool NotificacoesConclusoes { get; set; } = true;

    [Display(Name = "Relatórios Semanais")]
    public bool RelatoriosSemanais { get; set; } = false;

    // Aparência
    [StringLength(20)]
    [Display(Name = "Tema")]
    public string Tema { get; set; } = "claro"; // claro, escuro, auto

    [StringLength(10)]
    [Display(Name = "Idioma")]
    public string Idioma { get; set; } = "pt-BR";

    // Paginação
    [Range(10, 100)]
    [Display(Name = "Itens por Página")]
    public int ItensPorPagina { get; set; } = 20;

    // Datas
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime UltimaAtualizacao { get; set; } = DateTime.UtcNow;

    // Navegação
    public Usuario Usuario { get; set; } = null!;
}
