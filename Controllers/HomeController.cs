using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaEAD.Data;
using PlataformaEAD.Models;

namespace PlataformaEAD.Controllers;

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
        ViewBag.TotalAlunos = await _context.Alunos.CountAsync();
        
        // Contagem de cursos
        ViewBag.TotalCursos = await _context.Cursos.CountAsync();
        
        // Contagem de matrículas ativas
        ViewBag.TotalMatriculas = await _context.Matriculas
            .Where(m => m.Status == StatusMatricula.Ativo)
            .CountAsync();
        
        // Contagem total de todas as matrículas
        ViewBag.TotalMatriculasGeral = await _context.Matriculas.CountAsync();
        
        // Contagem de matrículas concluídas
        ViewBag.MatriculasConcluidas = await _context.Matriculas
            .Where(m => m.Status == StatusMatricula.Concluido)
            .CountAsync();
        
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
