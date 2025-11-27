using Microsoft.EntityFrameworkCore;
using PlataformaEAD.Models;

namespace PlataformaEAD.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Aluno> Alunos { get; set; } = null!;
    public DbSet<Curso> Cursos { get; set; } = null!;
    public DbSet<Matricula> Matriculas { get; set; } = null!;
    public DbSet<Usuario> Usuarios { get; set; } = null!;
    public DbSet<Categoria> Categorias { get; set; } = null!;
    public DbSet<Certificado> Certificados { get; set; } = null!;
    public DbSet<LogAtividade> LogsAtividade { get; set; } = null!;
    public DbSet<Configuracao> Configuracoes { get; set; } = null!;
    public DbSet<Notificacao> Notificacoes { get; set; } = null!;
    public DbSet<PreferenciaUsuario> PreferenciasUsuarios { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuração da entidade Aluno
        modelBuilder.Entity<Aluno>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Nome).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Email).HasMaxLength(100);
            entity.Property(a => a.Telefone).HasMaxLength(20);
            entity.Property(a => a.CPF).HasMaxLength(14);
            entity.Property(a => a.Endereco).HasMaxLength(200);
            entity.Property(a => a.Cidade).HasMaxLength(100);
            entity.Property(a => a.Estado).HasMaxLength(2);
            entity.Property(a => a.CEP).HasMaxLength(10);
            entity.Property(a => a.FotoUrl).HasMaxLength(500);
            entity.Property(a => a.Observacoes).HasMaxLength(1000);
            entity.Property(a => a.DataCadastro).HasColumnType("timestamp with time zone");
            entity.Property(a => a.DataNascimento).HasColumnType("timestamp with time zone");
            entity.HasIndex(a => a.Email).IsUnique();
            entity.HasIndex(a => a.CPF).IsUnique();
        });

        // Configuração da entidade Categoria
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nome).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Descricao).HasMaxLength(500);
            entity.Property(c => c.Icone).HasMaxLength(50);
            entity.Property(c => c.Cor).HasMaxLength(7);
            entity.Property(c => c.DataCriacao).HasColumnType("timestamp with time zone");
        });

        // Configuração da entidade Curso
        modelBuilder.Entity<Curso>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Titulo).IsRequired().HasMaxLength(200);
            entity.Property(c => c.Descricao).HasMaxLength(1000);
            entity.Property(c => c.PrecoBase).IsRequired().HasPrecision(18, 2);
            entity.Property(c => c.CargaHoraria).IsRequired();
            entity.Property(c => c.ImagemUrl).HasMaxLength(500);
            entity.Property(c => c.Instrutor).HasMaxLength(100);
            entity.Property(c => c.Nivel).HasConversion<string>();
            entity.Property(c => c.DataCriacao).HasColumnType("timestamp with time zone");
            
            entity.HasOne(c => c.Categoria)
                .WithMany(cat => cat.Cursos)
                .HasForeignKey(c => c.CategoriaId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Configuração da entidade Matrícula (N:N com carga)
        modelBuilder.Entity<Matricula>(entity =>
        {
            // Chave composta
            entity.HasKey(m => new { m.AlunoId, m.CursoId });

            // Configuração de precisão decimal
            entity.Property(m => m.PrecoPago)
                .IsRequired()
                .HasPrecision(18, 2);

            entity.Property(m => m.NotaFinal)
                .HasPrecision(4, 2);

            // Configuração de data com timestamp UTC (timestamp with time zone no PostgreSQL)
            entity.Property(m => m.Data)
                .IsRequired()
                .HasColumnType("timestamp with time zone");

            entity.Property(m => m.Status)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(m => m.Progresso)
                .IsRequired();

            // Relacionamentos com DeleteBehavior.Restrict
            entity.HasOne(m => m.Aluno)
                .WithMany(a => a.Matriculas)
                .HasForeignKey(m => m.AlunoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.Curso)
                .WithMany(c => c.Matriculas)
                .HasForeignKey(m => m.CursoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuração da entidade Usuario
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.NomeCompleto).IsRequired().HasMaxLength(150);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
            entity.Property(u => u.SenhaHash).IsRequired().HasMaxLength(255);
            entity.Property(u => u.DataCriacao).IsRequired().HasColumnType("timestamp with time zone");
            entity.Property(u => u.Ativo).IsRequired();
            entity.HasIndex(u => u.Email).IsUnique();
        });

        // Configuração da entidade Certificado
        modelBuilder.Entity<Certificado>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Codigo).IsRequired().HasMaxLength(50);
            entity.Property(c => c.NotaFinal).HasPrecision(4, 2);
            entity.Property(c => c.UrlCertificado).HasMaxLength(500);
            entity.Property(c => c.DataEmissao).HasColumnType("timestamp with time zone");
            entity.HasIndex(c => c.Codigo).IsUnique();

            entity.HasOne(c => c.Aluno)
                .WithMany(a => a.Certificados)
                .HasForeignKey(c => c.AlunoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.Curso)
                .WithMany(c => c.Certificados)
                .HasForeignKey(c => c.CursoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configuração da entidade LogAtividade
        modelBuilder.Entity<LogAtividade>(entity =>
        {
            entity.HasKey(l => l.Id);
            entity.Property(l => l.NomeUsuario).HasMaxLength(100);
            entity.Property(l => l.Descricao).IsRequired().HasMaxLength(500);
            entity.Property(l => l.EntidadeAfetada).HasMaxLength(100);
            entity.Property(l => l.EnderecoIP).HasMaxLength(50);
            entity.Property(l => l.UserAgent).HasMaxLength(500);
            entity.Property(l => l.TipoAcao).HasConversion<string>();
            entity.Property(l => l.DataHora).HasColumnType("timestamp with time zone");

            entity.HasOne(l => l.Usuario)
                .WithMany()
                .HasForeignKey(l => l.UsuarioId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Configuração da entidade Configuracao
        modelBuilder.Entity<Configuracao>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Chave).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Valor).HasMaxLength(1000);
            entity.Property(c => c.Descricao).HasMaxLength(200);
            entity.Property(c => c.Tipo).HasMaxLength(50);
            entity.Property(c => c.UltimaAtualizacao).HasColumnType("timestamp with time zone");
            entity.HasIndex(c => c.Chave).IsUnique();
        });

        // Configuração da entidade Notificacao
        modelBuilder.Entity<Notificacao>(entity =>
        {
            entity.HasKey(n => n.Id);
            entity.Property(n => n.Titulo).IsRequired().HasMaxLength(200);
            entity.Property(n => n.Mensagem).IsRequired().HasMaxLength(1000);
            entity.Property(n => n.Link).HasMaxLength(500);
            entity.Property(n => n.Tipo).HasConversion<string>();
            entity.Property(n => n.DataCriacao).HasColumnType("timestamp with time zone");
            entity.Property(n => n.DataLeitura).HasColumnType("timestamp with time zone");

            entity.HasOne(n => n.Usuario)
                .WithMany()
                .HasForeignKey(n => n.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configuração da entidade PreferenciaUsuario
        modelBuilder.Entity<PreferenciaUsuario>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Tema).HasMaxLength(20);
            entity.Property(p => p.Idioma).HasMaxLength(10);
            entity.Property(p => p.DataCriacao).HasColumnType("timestamp with time zone");
            entity.Property(p => p.UltimaAtualizacao).HasColumnType("timestamp with time zone");
            entity.HasIndex(p => p.UsuarioId).IsUnique(); // Uma preferência por usuário

            entity.HasOne(p => p.Usuario)
                .WithMany()
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed de dados iniciais
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Categorias iniciais
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nome = "Programação", Descricao = "Cursos de desenvolvimento de software", Icone = "fas fa-code", Cor = "#4f46e5", Ativo = true, DataCriacao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Categoria { Id = 2, Nome = "Design", Descricao = "Cursos de design gráfico e UX/UI", Icone = "fas fa-palette", Cor = "#ec4899", Ativo = true, DataCriacao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Categoria { Id = 3, Nome = "Marketing", Descricao = "Cursos de marketing digital", Icone = "fas fa-bullhorn", Cor = "#f59e0b", Ativo = true, DataCriacao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Categoria { Id = 4, Nome = "Negócios", Descricao = "Cursos de gestão e empreendedorismo", Icone = "fas fa-briefcase", Cor = "#10b981", Ativo = true, DataCriacao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Categoria { Id = 5, Nome = "Dados", Descricao = "Cursos de ciência e análise de dados", Icone = "fas fa-chart-bar", Cor = "#6366f1", Ativo = true, DataCriacao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // Configurações iniciais
        modelBuilder.Entity<Configuracao>().HasData(
            new Configuracao { Id = 1, Chave = "NomePlataforma", Valor = "PlataformaEAD", Descricao = "Nome da plataforma", Tipo = "string", UltimaAtualizacao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Configuracao { Id = 2, Chave = "EmailSuporte", Valor = "suporte@plataformaead.com", Descricao = "Email de suporte", Tipo = "string", UltimaAtualizacao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Configuracao { Id = 3, Chave = "DescontoMaximo", Valor = "50", Descricao = "Desconto máximo permitido (%)", Tipo = "int", UltimaAtualizacao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Configuracao { Id = 4, Chave = "NotaMinimaAprovacao", Valor = "7", Descricao = "Nota mínima para aprovação", Tipo = "decimal", UltimaAtualizacao = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}
