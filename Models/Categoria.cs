using System.ComponentModel.DataAnnotations;

namespace PlataformaEAD.Models;

/// <summary>
/// Representa uma categoria de cursos (ex: Programação, Design, Marketing)
/// </summary>
public class Categoria
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome da categoria é obrigatório")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres")]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    [StringLength(50)]
    [Display(Name = "Ícone")]
    public string Icone { get; set; } = "fas fa-folder"; // Ícone FontAwesome

    [StringLength(7)]
    [Display(Name = "Cor")]
    public string Cor { get; set; } = "#4f46e5"; // Cor hexadecimal

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; } = true;

    [Display(Name = "Data de Criação")]
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    // Navegação
    public ICollection<Curso> Cursos { get; set; } = new List<Curso>();
}
