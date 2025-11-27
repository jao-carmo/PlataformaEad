using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaEAD.Data;
using PlataformaEAD.Models;
using System.Text.Json;

namespace PlataformaEAD.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Contagem de alunos
        var totalAlunos = await _context.Alunos.CountAsync();
        ViewBag.TotalAlunos = totalAlunos;
        
        // Contagem de cursos
        var totalCursos = await _context.Cursos.CountAsync();
        ViewBag.TotalCursos = totalCursos;
        
        // Contagem de matrículas ativas
        var totalMatriculasAtivas = await _context.Matriculas
            .Where(m => m.Status == StatusMatricula.Ativo)
            .CountAsync();
        ViewBag.TotalMatriculas = totalMatriculasAtivas;
        
        // Contagem total de todas as matrículas
        var totalMatriculasGeral = await _context.Matriculas.CountAsync();
        ViewBag.TotalMatriculasGeral = totalMatriculasGeral;
        
        // Contagem de matrículas concluídas
        var matriculasConcluidas = await _context.Matriculas
            .Where(m => m.Status == StatusMatricula.Concluido)
            .CountAsync();
        ViewBag.MatriculasConcluidas = matriculasConcluidas;

        var matriculasCanceladas = await _context.Matriculas
            .Where(m => m.Status == StatusMatricula.Cancelado)
            .CountAsync();

        var statusLabels = new[] { "Ativas", "Concluídas", "Canceladas" };
        var statusValues = new[]
        {
            totalMatriculasAtivas,
            matriculasConcluidas,
            matriculasCanceladas
        };

        ViewBag.StatusLabels = JsonSerializer.Serialize(statusLabels);
        ViewBag.StatusValues = JsonSerializer.Serialize(statusValues);

        var cursos = await _context.Matriculas
            .Include(m => m.Curso)
            .GroupBy(m => m.Curso != null ? m.Curso.Titulo : "Sem curso")
            .Select(g => new { Curso = g.Key, Quantidade = g.Count() })
            .OrderByDescending(g => g.Quantidade)
            .Take(6)
            .ToListAsync();

        ViewBag.CursoLabels = JsonSerializer.Serialize(cursos.Select(c => c.Curso));
        ViewBag.CursoValues = JsonSerializer.Serialize(cursos.Select(c => c.Quantidade));
        
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
