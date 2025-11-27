using Microsoft.EntityFrameworkCore;
using PlataformaEAD.Data;
using PlataformaEAD.Models;
using System.Text;

namespace PlataformaEAD.Services;

/// <summary>
/// Dados agregados para relatórios
/// </summary>
public class DadosRelatorio
{
    public int TotalAlunos { get; set; }
    public int TotalAlunosAtivos { get; set; }
    public int TotalCursos { get; set; }
    public int TotalCursosAtivos { get; set; }
    public int TotalMatriculas { get; set; }
    public int MatriculasAtivas { get; set; }
    public int MatriculasConcluidas { get; set; }
    public int MatriculasCanceladas { get; set; }
    public int TotalCertificados { get; set; }
    public decimal ReceitaTotal { get; set; }
    public decimal ReceitaMesAtual { get; set; }
    public decimal TicketMedio { get; set; }
    public double MediaProgresso { get; set; }
    public double MediaNotas { get; set; }
    public int NovosAlunosMes { get; set; }
    public int NovasMatriculasMes { get; set; }
}

public class CursoPopular
{
    public int CursoId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public int TotalMatriculas { get; set; }
    public decimal ReceitaTotal { get; set; }
    public double MediaProgresso { get; set; }
}

public class AlunoDestaque
{
    public int AlunoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int TotalCursos { get; set; }
    public int CursosConcluidos { get; set; }
    public double MediaNotas { get; set; }
}

public class MatriculaMes
{
    public int Ano { get; set; }
    public int Mes { get; set; }
    public string MesNome { get; set; } = string.Empty;
    public int Total { get; set; }
    public decimal Receita { get; set; }
}

/// <summary>
/// Interface para o serviço de relatórios
/// </summary>
public interface IRelatorioService
{
    Task<DadosRelatorio> GetDadosGeraisAsync();
    Task<IEnumerable<CursoPopular>> GetCursosMaisPopularesAsync(int quantidade = 10);
    Task<IEnumerable<AlunoDestaque>> GetAlunosDestaqueAsync(int quantidade = 10);
    Task<IEnumerable<MatriculaMes>> GetMatriculasPorMesAsync(int meses = 12);
    Task<string> ExportarAlunosCsvAsync();
    Task<string> ExportarCursosCsvAsync();
    Task<string> ExportarMatriculasCsvAsync();
}

/// <summary>
/// Serviço para geração de relatórios e estatísticas
/// </summary>
public class RelatorioService : IRelatorioService
{
    private readonly ApplicationDbContext _context;

    public RelatorioService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DadosRelatorio> GetDadosGeraisAsync()
    {
        var inicioMes = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        
        var totalAlunos = await _context.Alunos.CountAsync();
        var totalAlunosAtivos = await _context.Alunos.CountAsync(a => a.Ativo);
        var totalCursos = await _context.Cursos.CountAsync();
        var totalCursosAtivos = await _context.Cursos.CountAsync(c => c.Ativo);
        var totalMatriculas = await _context.Matriculas.CountAsync();
        var matriculasAtivas = await _context.Matriculas.CountAsync(m => m.Status == StatusMatricula.Ativo);
        var matriculasConcluidas = await _context.Matriculas.CountAsync(m => m.Status == StatusMatricula.Concluido);
        var matriculasCanceladas = await _context.Matriculas.CountAsync(m => m.Status == StatusMatricula.Cancelado);
        var totalCertificados = await _context.Certificados.CountAsync();
        var receitaTotal = await _context.Matriculas.SumAsync(m => m.PrecoPago);
        var receitaMesAtual = await _context.Matriculas
            .Where(m => m.Data >= inicioMes)
            .SumAsync(m => m.PrecoPago);
        var novosAlunosMes = await _context.Alunos.CountAsync(a => a.DataCadastro >= inicioMes);
        var novasMatriculasMes = await _context.Matriculas.CountAsync(m => m.Data >= inicioMes);

        var mediaProgresso = totalMatriculas > 0 
            ? await _context.Matriculas.AverageAsync(m => m.Progresso) 
            : 0;
        
        var mediaNotas = await _context.Matriculas
            .Where(m => m.NotaFinal.HasValue)
            .AverageAsync(m => (double?)m.NotaFinal) ?? 0;

        var ticketMedio = totalMatriculas > 0 ? receitaTotal / totalMatriculas : 0;

        return new DadosRelatorio
        {
            TotalAlunos = totalAlunos,
            TotalAlunosAtivos = totalAlunosAtivos,
            TotalCursos = totalCursos,
            TotalCursosAtivos = totalCursosAtivos,
            TotalMatriculas = totalMatriculas,
            MatriculasAtivas = matriculasAtivas,
            MatriculasConcluidas = matriculasConcluidas,
            MatriculasCanceladas = matriculasCanceladas,
            TotalCertificados = totalCertificados,
            ReceitaTotal = receitaTotal,
            ReceitaMesAtual = receitaMesAtual,
            TicketMedio = ticketMedio,
            MediaProgresso = mediaProgresso,
            MediaNotas = mediaNotas,
            NovosAlunosMes = novosAlunosMes,
            NovasMatriculasMes = novasMatriculasMes
        };
    }

    public async Task<IEnumerable<CursoPopular>> GetCursosMaisPopularesAsync(int quantidade = 10)
    {
        return await _context.Cursos
            .Select(c => new CursoPopular
            {
                CursoId = c.Id,
                Titulo = c.Titulo,
                TotalMatriculas = c.Matriculas.Count,
                ReceitaTotal = c.Matriculas.Sum(m => m.PrecoPago),
                MediaProgresso = c.Matriculas.Count > 0 ? c.Matriculas.Average(m => m.Progresso) : 0
            })
            .OrderByDescending(c => c.TotalMatriculas)
            .Take(quantidade)
            .ToListAsync();
    }

    public async Task<IEnumerable<AlunoDestaque>> GetAlunosDestaqueAsync(int quantidade = 10)
    {
        return await _context.Alunos
            .Select(a => new AlunoDestaque
            {
                AlunoId = a.Id,
                Nome = a.Nome,
                TotalCursos = a.Matriculas.Count,
                CursosConcluidos = a.Matriculas.Count(m => m.Status == StatusMatricula.Concluido),
                MediaNotas = a.Matriculas.Where(m => m.NotaFinal.HasValue).Average(m => (double?)m.NotaFinal) ?? 0
            })
            .OrderByDescending(a => a.CursosConcluidos)
            .ThenByDescending(a => a.MediaNotas)
            .Take(quantidade)
            .ToListAsync();
    }

    public async Task<IEnumerable<MatriculaMes>> GetMatriculasPorMesAsync(int meses = 12)
    {
        var dataInicio = DateTime.UtcNow.AddMonths(-meses + 1);
        var mesInicio = new DateTime(dataInicio.Year, dataInicio.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var matriculas = await _context.Matriculas
            .Where(m => m.Data >= mesInicio)
            .ToListAsync();

        var resultado = matriculas
            .GroupBy(m => new { m.Data.Year, m.Data.Month })
            .Select(g => new MatriculaMes
            {
                Ano = g.Key.Year,
                Mes = g.Key.Month,
                MesNome = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM/yy"),
                Total = g.Count(),
                Receita = g.Sum(m => m.PrecoPago)
            })
            .OrderBy(m => m.Ano)
            .ThenBy(m => m.Mes)
            .ToList();

        return resultado;
    }

    public async Task<string> ExportarAlunosCsvAsync()
    {
        var alunos = await _context.Alunos
            .Include(a => a.Matriculas)
            .OrderBy(a => a.Nome)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("ID,Nome,Email,Telefone,CPF,Cidade,Estado,Ativo,Data Cadastro,Total Cursos");

        foreach (var aluno in alunos)
        {
            sb.AppendLine($"{aluno.Id},\"{aluno.Nome}\",{aluno.Email},{aluno.Telefone},{aluno.CPF},{aluno.Cidade},{aluno.Estado},{aluno.Ativo},{aluno.DataCadastro:dd/MM/yyyy},{aluno.Matriculas.Count}");
        }

        return sb.ToString();
    }

    public async Task<string> ExportarCursosCsvAsync()
    {
        var cursos = await _context.Cursos
            .Include(c => c.Matriculas)
            .Include(c => c.Categoria)
            .OrderBy(c => c.Titulo)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("ID,Título,Categoria,Preço,Carga Horária,Nível,Instrutor,Ativo,Data Criação,Total Matrículas,Receita");

        foreach (var curso in cursos)
        {
            var receita = curso.Matriculas.Sum(m => m.PrecoPago);
            sb.AppendLine($"{curso.Id},\"{curso.Titulo}\",\"{curso.Categoria?.Nome}\",{curso.PrecoBase:F2},{curso.CargaHoraria},{curso.Nivel},{curso.Instrutor},{curso.Ativo},{curso.DataCriacao:dd/MM/yyyy},{curso.Matriculas.Count},{receita:F2}");
        }

        return sb.ToString();
    }

    public async Task<string> ExportarMatriculasCsvAsync()
    {
        var matriculas = await _context.Matriculas
            .Include(m => m.Aluno)
            .Include(m => m.Curso)
            .OrderByDescending(m => m.Data)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Aluno,Curso,Data,Status,Progresso,Preço Pago,Nota Final");

        foreach (var m in matriculas)
        {
            sb.AppendLine($"\"{m.Aluno.Nome}\",\"{m.Curso.Titulo}\",{m.Data:dd/MM/yyyy},{m.Status},{m.Progresso}%,{m.PrecoPago:F2},{m.NotaFinal?.ToString("F1") ?? "-"}");
        }

        return sb.ToString();
    }
}
