using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlataformaEAD.Models;

/// <summary>
/// Representa um certificado de conclusão de curso
/// </summary>
public class Certificado
{
    public int Id { get; set; }

    [Required]
    public int AlunoId { get; set; }

    [Required]
    public int CursoId { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Código do Certificado")]
    public string Codigo { get; set; } = string.Empty; // Código único de validação

    [Display(Name = "Data de Emissão")]
    public DateTime DataEmissao { get; set; } = DateTime.UtcNow;

    [Range(0, 10)]
    [Column(TypeName = "decimal(4,2)")]
    [Display(Name = "Nota Final")]
    public decimal NotaFinal { get; set; }

    [Display(Name = "Carga Horária")]
    public int CargaHoraria { get; set; }

    [StringLength(500)]
    [Display(Name = "URL do Certificado")]
    public string? UrlCertificado { get; set; }

    [Display(Name = "Válido")]
    public bool Valido { get; set; } = true;

    // Navegação
    public Aluno Aluno { get; set; } = null!;
    public Curso Curso { get; set; } = null!;
}
