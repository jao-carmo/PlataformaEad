using Microsoft.EntityFrameworkCore;
using PlataformaEAD.Data;
using PlataformaEAD.Models;

namespace PlataformaEAD.Services;

/// <summary>
/// Interface para o serviço de dashboard
/// </summary>
public interface IDashboardService
{
    Task<DashboardData> GetDashboardDataAsync();
}

/// <summary>
/// Dados para o dashboard
/// </summary>
public class DashboardData
{
    // Cards principais
    public int TotalAlunos { get; set; }
    public int TotalCursos { get; set; }
    public int MatriculasAtivas { get; set; }
    public decimal ReceitaTotal { get; set; }
    
    // Variação percentual (comparado ao mês anterior)
    public double VariacaoAlunos { get; set; }
    public double VariacaoCursos { get; set; }
    public double VariacaoMatriculas { get; set; }
    public double VariacaoReceita { get; set; }
    
    // Gráfico de status
    public int[] StatusMatriculas { get; set; } = new int[3]; // Ativas, Concluídas, Canceladas
    
    // Gráfico de matrículas por mês (últimos 6 meses)
    public string[] MesesLabels { get; set; } = Array.Empty<string>();
    public int[] MatriculasPorMes { get; set; } = Array.Empty<int>();
    public decimal[] ReceitaPorMes { get; set; } = Array.Empty<decimal>();
    
    // Top cursos
    public List<CursoResumo> TopCursos { get; set; } = new();
    
    // Atividades recentes
    public List<AtividadeRecente> AtividadesRecentes { get; set; } = new();
    
    // Alertas
    public List<Alerta> Alertas { get; set; } = new();
}

public class CursoResumo
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public int TotalAlunos { get; set; }
    public decimal Receita { get; set; }
    public int ProgressoMedio { get; set; }
}

public class AtividadeRecente
{
    public string Tipo { get; set; } = string.Empty; // matricula, conclusao, novo_aluno
    public string Descricao { get; set; } = string.Empty;
    public DateTime Data { get; set; }
    public string Icone { get; set; } = string.Empty;
    public string Cor { get; set; } = string.Empty;
}

public class Alerta
{
    public string Tipo { get; set; } = string.Empty; // info, warning, danger, success
    public string Titulo { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
    public string Icone { get; set; } = string.Empty;
}

/// <summary>
/// Serviço para dados do dashboard
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;

    public DashboardService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardData> GetDashboardDataAsync()
    {
        var hoje = DateTime.UtcNow.Date;
        var inicioMesAtual = new DateTime(hoje.Year, hoje.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var inicioMesAnterior = inicioMesAtual.AddMonths(-1);

        var data = new DashboardData
        {
            // Cards principais
            TotalAlunos = await _context.Alunos.CountAsync(),
            TotalCursos = await _context.Cursos.CountAsync(),
            MatriculasAtivas = await _context.Matriculas.CountAsync(m => m.Status == StatusMatricula.Ativo),
            ReceitaTotal = await _context.Matriculas.SumAsync(m => m.PrecoPago),

            // Status de matrículas
            StatusMatriculas = new[]
            {
                await _context.Matriculas.CountAsync(m => m.Status == StatusMatricula.Ativo),
                await _context.Matriculas.CountAsync(m => m.Status == StatusMatricula.Concluido),
                await _context.Matriculas.CountAsync(m => m.Status == StatusMatricula.Cancelado)
            }
        };

        // Calcular variações
        var alunosMesAtual = await _context.Alunos.CountAsync(a => a.DataCadastro >= inicioMesAtual);
        var alunosMesAnterior = await _context.Alunos.CountAsync(a => a.DataCadastro >= inicioMesAnterior && a.DataCadastro < inicioMesAtual);
        data.VariacaoAlunos = alunosMesAnterior > 0 ? ((alunosMesAtual - alunosMesAnterior) / (double)alunosMesAnterior) * 100 : 100;

        var matriculasMesAtual = await _context.Matriculas.CountAsync(m => m.Data >= inicioMesAtual);
        var matriculasMesAnterior = await _context.Matriculas.CountAsync(m => m.Data >= inicioMesAnterior && m.Data < inicioMesAtual);
        data.VariacaoMatriculas = matriculasMesAnterior > 0 ? ((matriculasMesAtual - matriculasMesAnterior) / (double)matriculasMesAnterior) * 100 : 100;

        var receitaMesAtual = await _context.Matriculas.Where(m => m.Data >= inicioMesAtual).SumAsync(m => m.PrecoPago);
        var receitaMesAnterior = await _context.Matriculas.Where(m => m.Data >= inicioMesAnterior && m.Data < inicioMesAtual).SumAsync(m => m.PrecoPago);
        data.VariacaoReceita = receitaMesAnterior > 0 ? (double)((receitaMesAtual - receitaMesAnterior) / receitaMesAnterior) * 100 : 100;

        // Matrículas por mês (últimos 6 meses)
        var meses = new List<string>();
        var matriculasPorMes = new List<int>();
        var receitaPorMes = new List<decimal>();

        for (int i = 5; i >= 0; i--)
        {
            var mes = hoje.AddMonths(-i);
            var inicioMes = new DateTime(mes.Year, mes.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var fimMes = inicioMes.AddMonths(1);

            meses.Add(mes.ToString("MMM"));
            matriculasPorMes.Add(await _context.Matriculas.CountAsync(m => m.Data >= inicioMes && m.Data < fimMes));
            receitaPorMes.Add(await _context.Matriculas.Where(m => m.Data >= inicioMes && m.Data < fimMes).SumAsync(m => m.PrecoPago));
        }

        data.MesesLabels = meses.ToArray();
        data.MatriculasPorMes = matriculasPorMes.ToArray();
        data.ReceitaPorMes = receitaPorMes.ToArray();

        // Top cursos
        data.TopCursos = await _context.Cursos
            .Select(c => new CursoResumo
            {
                Id = c.Id,
                Titulo = c.Titulo,
                TotalAlunos = c.Matriculas.Count,
                Receita = c.Matriculas.Sum(m => m.PrecoPago),
                ProgressoMedio = c.Matriculas.Count > 0 ? (int)c.Matriculas.Average(m => m.Progresso) : 0
            })
            .OrderByDescending(c => c.TotalAlunos)
            .Take(5)
            .ToListAsync();

        // Atividades recentes
        var matriculasRecentes = await _context.Matriculas
            .Include(m => m.Aluno)
            .Include(m => m.Curso)
            .OrderByDescending(m => m.Data)
            .Take(5)
            .ToListAsync();

        data.AtividadesRecentes = matriculasRecentes.Select(m => new AtividadeRecente
        {
            Tipo = m.Status == StatusMatricula.Concluido ? "conclusao" : "matricula",
            Descricao = m.Status == StatusMatricula.Concluido
                ? $"{m.Aluno.Nome} concluiu {m.Curso.Titulo}"
                : $"{m.Aluno.Nome} matriculou-se em {m.Curso.Titulo}",
            Data = m.Data,
            Icone = m.Status == StatusMatricula.Concluido ? "fas fa-trophy" : "fas fa-user-plus",
            Cor = m.Status == StatusMatricula.Concluido ? "success" : "primary"
        }).ToList();

        // Alertas
        data.Alertas = new List<Alerta>();

        var matriculasParadas = await _context.Matriculas
            .CountAsync(m => m.Status == StatusMatricula.Ativo && m.Progresso < 50);
        
        if (matriculasParadas > 0)
        {
            data.Alertas.Add(new Alerta
            {
                Tipo = "warning",
                Titulo = "Atenção",
                Mensagem = $"{matriculasParadas} alunos com progresso abaixo de 50%",
                Icone = "fas fa-exclamation-triangle"
            });
        }

        var cursosInativos = await _context.Cursos.CountAsync(c => !c.Ativo);
        if (cursosInativos > 0)
        {
            data.Alertas.Add(new Alerta
            {
                Tipo = "info",
                Titulo = "Informação",
                Mensagem = $"{cursosInativos} cursos inativos no sistema",
                Icone = "fas fa-info-circle"
            });
        }

        return data;
    }
}
