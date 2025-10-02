using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlataformaEAD.Models;

public enum StatusMatricula
{
    Ativo,
    Concluido,
    Cancelado
}

public class Matricula
{
    // Chave composta
    public int AlunoId { get; set; }
    public int CursoId { get; set; }

    [Required(ErrorMessage = "A data é obrigatória")]
    public DateTime Data { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "O preço pago é obrigatório")]
    [Range(0, double.MaxValue, ErrorMessage = "O preço pago deve ser maior ou igual a zero")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecoPago { get; set; }

    [Required(ErrorMessage = "O status é obrigatório")]
    public StatusMatricula Status { get; set; } = StatusMatricula.Ativo;

    [Required(ErrorMessage = "O progresso é obrigatório")]
    [Range(0, 100, ErrorMessage = "O progresso deve estar entre 0 e 100")]
    public int Progresso { get; set; } = 0;

    [Range(0, 10, ErrorMessage = "A nota final deve estar entre 0 e 10")]
    public decimal? NotaFinal { get; set; }

    // Navegação
    public Aluno Aluno { get; set; } = null!;
    public Curso Curso { get; set; } = null!;
}
