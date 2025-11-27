using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlataformaEAD.Services;
using System.Text;

namespace PlataformaEAD.Controllers;

[Authorize]
public class RelatoriosController : Controller
{
    private readonly IRelatorioService _relatorioService;
    private readonly IDashboardService _dashboardService;

    public RelatoriosController(IRelatorioService relatorioService, IDashboardService dashboardService)
    {
        _relatorioService = relatorioService;
        _dashboardService = dashboardService;
    }

    // GET: Relatorios
    public async Task<IActionResult> Index()
    {
        var dados = await _relatorioService.GetDadosGeraisAsync();
        return View(dados);
    }

    // GET: Relatorios/Dashboard
    public async Task<IActionResult> Dashboard()
    {
        var dashboardData = await _dashboardService.GetDashboardDataAsync();
        return View(dashboardData);
    }

    // GET: Relatorios/CursosPopulares
    public async Task<IActionResult> CursosPopulares()
    {
        var cursos = await _relatorioService.GetCursosMaisPopularesAsync(20);
        return View(cursos);
    }

    // GET: Relatorios/AlunosDestaque
    public async Task<IActionResult> AlunosDestaque()
    {
        var alunos = await _relatorioService.GetAlunosDestaqueAsync(20);
        return View(alunos);
    }

    // GET: Relatorios/MatriculasMensais
    public async Task<IActionResult> MatriculasMensais()
    {
        var matriculas = await _relatorioService.GetMatriculasPorMesAsync(12);
        return View(matriculas);
    }

    // GET: Relatorios/ExportarAlunos
    public async Task<IActionResult> ExportarAlunos()
    {
        var csv = await _relatorioService.ExportarAlunosCsvAsync();
        var bytes = Encoding.UTF8.GetBytes(csv);
        return File(bytes, "text/csv", $"alunos_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
    }

    // GET: Relatorios/ExportarCursos
    public async Task<IActionResult> ExportarCursos()
    {
        var csv = await _relatorioService.ExportarCursosCsvAsync();
        var bytes = Encoding.UTF8.GetBytes(csv);
        return File(bytes, "text/csv", $"cursos_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
    }

    // GET: Relatorios/ExportarMatriculas
    public async Task<IActionResult> ExportarMatriculas()
    {
        var csv = await _relatorioService.ExportarMatriculasCsvAsync();
        var bytes = Encoding.UTF8.GetBytes(csv);
        return File(bytes, "text/csv", $"matriculas_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
    }
}
