using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlataformaEAD.Models;

/// <summary>
/// Nível de dificuldade do curso
/// </summary>
public enum NivelCurso
{
    Iniciante,
    Intermediario,
    Avancado,
    Expert
}

public class Curso
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório")]
    [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "A descrição deve ter no máximo 1000 caracteres")]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "O preço base é obrigatório")]
    [Range(0, double.MaxValue, ErrorMessage = "O preço base deve ser maior ou igual a zero")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Preço Base")]
    public decimal PrecoBase { get; set; }

    [Required(ErrorMessage = "A carga horária é obrigatória")]
    [Range(1, int.MaxValue, ErrorMessage = "A carga horária deve ser maior que zero")]
    [Display(Name = "Carga Horária")]
    public int CargaHoraria { get; set; }

    // Novos campos
    [Display(Name = "Categoria")]
    public int? CategoriaId { get; set; }

    [Display(Name = "Nível")]
    public NivelCurso Nivel { get; set; } = NivelCurso.Iniciante;

    [StringLength(500)]
    [Display(Name = "URL da Imagem")]
    public string? ImagemUrl { get; set; }

    [StringLength(100)]
    [Display(Name = "Instrutor")]
    public string? Instrutor { get; set; }

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; } = true;

    [Display(Name = "Data de Criação")]
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    [Display(Name = "Número de Módulos")]
    [Range(1, 100)]
    public int NumeroModulos { get; set; } = 1;

    // Navegação
    public Categoria? Categoria { get; set; }
    public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    public ICollection<Certificado> Certificados { get; set; } = new List<Certificado>();
}
