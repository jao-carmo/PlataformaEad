using System.ComponentModel.DataAnnotations;

namespace PlataformaEAD.Models;

/// <summary>
/// Armazena configurações do sistema
/// </summary>
public class Configuracao
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Chave")]
    public string Chave { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Valor")]
    public string? Valor { get; set; }

    [StringLength(200)]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    [StringLength(50)]
    [Display(Name = "Tipo")]
    public string Tipo { get; set; } = "string"; // string, int, bool, decimal, json

    [Display(Name = "Última Atualização")]
    public DateTime UltimaAtualizacao { get; set; } = DateTime.UtcNow;
}
