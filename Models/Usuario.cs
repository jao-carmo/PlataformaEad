using System.ComponentModel.DataAnnotations;

namespace PlataformaEAD.Models;

/// <summary>
/// Representa um usuário do sistema com credenciais de acesso.
/// Esta classe armazena informações de autenticação e perfil básico.
/// </summary>
public class Usuario
{
    // Propriedade Id: Identificador único do usuário no banco de dados
    // É a chave primária (PRIMARY KEY) da tabela Usuarios
    public int Id { get; set; }

    // NomeCompleto: Armazena o nome completo do usuário
    // [Required] = campo obrigatório, não pode ser null ou vazio
    // [StringLength(150)] = máximo de 150 caracteres permitidos
    [Required(ErrorMessage = "O nome completo é obrigatório")]
    [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres")]
    public string NomeCompleto { get; set; } = string.Empty;

    // Email: Usado como nome de usuário (username) para login
    // [Required] = obrigatório
    // [EmailAddress] = valida se está no formato de email (ex: usuario@email.com)
    // [StringLength(100)] = máximo 100 caracteres
    [Required(ErrorMessage = "O email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    // SenhaHash: Armazena a senha de forma segura usando HASH
    // NUNCA armazenamos a senha em texto puro (plain text)!
    // Usamos BCrypt.Net para criar um hash criptográfico irreversível
    // Exemplo: senha "123456" vira algo como "$2a$11$xZ3vK8..."
    [Required]
    [StringLength(255)]
    public string SenhaHash { get; set; } = string.Empty;

    // DataCriacao: Registra quando o usuário foi cadastrado
    // Útil para auditoria e relatórios
    [Required]
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    // Ativo: Flag para ativar/desativar usuário sem deletá-lo
    // Se false, o usuário não poderá fazer login
    // Útil para suspensões temporárias
    public bool Ativo { get; set; } = true;
}
