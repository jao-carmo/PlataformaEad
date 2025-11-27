using System.ComponentModel.DataAnnotations;

namespace PlataformaEAD.Models;

/// <summary>
/// Tipos de notificação do sistema
/// </summary>
public enum TipoNotificacao
{
    Info,
    Sucesso,
    Alerta,
    Erro,
    NovaMatricula,
    CursoConcluido,
    CertificadoGerado,
    Sistema
}

/// <summary>
/// Representa uma notificação para o usuário
/// </summary>
public class Notificacao
{
    public int Id { get; set; }

    [Required]
    public int UsuarioId { get; set; }

    [Required]
    [StringLength(200)]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    [Display(Name = "Mensagem")]
    public string Mensagem { get; set; } = string.Empty;

    [Display(Name = "Tipo")]
    public TipoNotificacao Tipo { get; set; } = TipoNotificacao.Info;

    [StringLength(500)]
    [Display(Name = "Link")]
    public string? Link { get; set; } // Link para redirecionar ao clicar

    [Display(Name = "Lida")]
    public bool Lida { get; set; } = false;

    [Display(Name = "Data de Criação")]
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    [Display(Name = "Data de Leitura")]
    public DateTime? DataLeitura { get; set; }

    // Navegação
    public Usuario Usuario { get; set; } = null!;
}
