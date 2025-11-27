using System.ComponentModel.DataAnnotations;

namespace PlataformaEAD.Models.ViewModels;

public class MatriculaViewModel
{
    [Required(ErrorMessage = "Selecione um aluno")]
    public int AlunoId { get; set; }

    [Required(ErrorMessage = "Selecione pelo menos um curso")]
    public List<int> CursoIds { get; set; } = new List<int>();

    [Range(0, 100, ErrorMessage = "O desconto deve estar entre 0 e 100%")]
    [Display(Name = "Desconto (%)")]
    public decimal Desconto { get; set; } = 0;
}

public class EditarMatriculaViewModel
{
    public int AlunoId { get; set; }
    public int CursoId { get; set; }
    public string AlunoNome { get; set; } = string.Empty;
    public string CursoTitulo { get; set; } = string.Empty;
    public int CargaHoraria { get; set; }
    public decimal PrecoOriginal { get; set; }

    [Required(ErrorMessage = "O preço pago é obrigatório")]
    [Range(0, double.MaxValue, ErrorMessage = "O preço pago deve ser maior ou igual a zero")]
    public decimal PrecoPago { get; set; }

    [Required(ErrorMessage = "O status é obrigatório")]
    public StatusMatricula Status { get; set; }

    [Required(ErrorMessage = "O progresso é obrigatório")]
    [Range(0, 100, ErrorMessage = "O progresso deve estar entre 0 e 100")]
    public int Progresso { get; set; }

    [Range(0, 10, ErrorMessage = "A nota final deve estar entre 0 e 10")]
    public decimal? NotaFinal { get; set; }

    public DateTime Data { get; set; }
}
