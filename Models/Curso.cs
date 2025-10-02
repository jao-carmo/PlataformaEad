using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlataformaEAD.Models;

public class Curso
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório")]
    [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres")]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "A descrição deve ter no máximo 1000 caracteres")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "O preço base é obrigatório")]
    [Range(0, double.MaxValue, ErrorMessage = "O preço base deve ser maior ou igual a zero")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecoBase { get; set; }

    [Required(ErrorMessage = "A carga horária é obrigatória")]
    [Range(1, int.MaxValue, ErrorMessage = "A carga horária deve ser maior que zero")]
    public int CargaHoraria { get; set; }

    // Navegação
    public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
}
