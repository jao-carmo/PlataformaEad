using System.ComponentModel.DataAnnotations;

namespace PlataformaEAD.Models;

public class Aluno
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email inválido")]
    [StringLength(100, ErrorMessage = "O email deve ter no máximo 100 caracteres")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "Telefone inválido")]
    [StringLength(20, ErrorMessage = "O telefone deve ter no máximo 20 caracteres")]
    [Display(Name = "Telefone")]
    public string? Telefone { get; set; }

    // Novos campos
    [StringLength(14)]
    [Display(Name = "CPF")]
    public string? CPF { get; set; }

    [Display(Name = "Data de Nascimento")]
    [DataType(DataType.Date)]
    public DateTime? DataNascimento { get; set; }

    [StringLength(200)]
    [Display(Name = "Endereço")]
    public string? Endereco { get; set; }

    [StringLength(100)]
    [Display(Name = "Cidade")]
    public string? Cidade { get; set; }

    [StringLength(2)]
    [Display(Name = "Estado")]
    public string? Estado { get; set; }

    [StringLength(10)]
    [Display(Name = "CEP")]
    public string? CEP { get; set; }

    [StringLength(500)]
    [Display(Name = "Foto URL")]
    public string? FotoUrl { get; set; }

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; } = true;

    [Display(Name = "Data de Cadastro")]
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    [StringLength(1000)]
    [Display(Name = "Observações")]
    public string? Observacoes { get; set; }

    // Navegação
    public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    public ICollection<Certificado> Certificados { get; set; } = new List<Certificado>();
}
