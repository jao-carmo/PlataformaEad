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
            entity.HasIndex(a => a.Email).IsUnique();
        });

        // Configuração da entidade Curso
        modelBuilder.Entity<Curso>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Titulo).IsRequired().HasMaxLength(200);
            entity.Property(c => c.Descricao).HasMaxLength(1000);
            entity.Property(c => c.PrecoBase)
                .IsRequired()
                .HasPrecision(18, 2);
            entity.Property(c => c.CargaHoraria).IsRequired();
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
    }
}
