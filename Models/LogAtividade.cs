using System.ComponentModel.DataAnnotations;

namespace PlataformaEAD.Models;

/// <summary>
/// Tipos de ação registradas no log
/// </summary>
public enum TipoAcao
{
    Login,
    Logout,
    CriarAluno,
    EditarAluno,
    ExcluirAluno,
    CriarCurso,
    EditarCurso,
    ExcluirCurso,
    CriarMatricula,
    EditarMatricula,
    CancelarMatricula,
    ConcluirMatricula,
    GerarCertificado,
    ExportarRelatorio,
    AlterarSenha,
    Outro
}

/// <summary>
/// Representa um registro de log de atividade do sistema (auditoria)
/// </summary>
public class LogAtividade
{
    public int Id { get; set; }

    [Required]
    public int? UsuarioId { get; set; }

    [StringLength(100)]
    [Display(Name = "Nome do Usuário")]
    public string NomeUsuario { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Tipo de Ação")]
    public TipoAcao TipoAcao { get; set; }

    [Required]
    [StringLength(500)]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Entidade Afetada")]
    public string? EntidadeAfetada { get; set; } // Ex: "Aluno", "Curso", "Matricula"

    [Display(Name = "ID da Entidade")]
    public int? EntidadeId { get; set; }

    [StringLength(50)]
    [Display(Name = "Endereço IP")]
    public string? EnderecoIP { get; set; }

    [StringLength(500)]
    [Display(Name = "User Agent")]
    public string? UserAgent { get; set; }

    [Display(Name = "Data/Hora")]
    public DateTime DataHora { get; set; } = DateTime.UtcNow;

    // Navegação
    public Usuario? Usuario { get; set; }
}
