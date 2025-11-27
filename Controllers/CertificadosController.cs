using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaEAD.Data;
using PlataformaEAD.Models;
using PlataformaEAD.Services;

namespace PlataformaEAD.Controllers;

[Authorize]
public class CertificadosController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ICertificadoService _certificadoService;

    public CertificadosController(ApplicationDbContext context, ICertificadoService certificadoService)
    {
        _context = context;
        _certificadoService = certificadoService;
    }

    // GET: Certificados
    public async Task<IActionResult> Index(string? searchString, int? alunoId, int? cursoId)
    {
        var query = _context.Certificados
            .Include(c => c.Aluno)
            .Include(c => c.Curso)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(c => 
                c.Aluno.Nome.Contains(searchString) || 
                c.Curso.Titulo.Contains(searchString) ||
                c.Codigo.Contains(searchString));
        }

        if (alunoId.HasValue)
            query = query.Where(c => c.AlunoId == alunoId.Value);

        if (cursoId.HasValue)
            query = query.Where(c => c.CursoId == cursoId.Value);

        ViewBag.SearchString = searchString;
        ViewBag.Alunos = await _context.Alunos.OrderBy(a => a.Nome).ToListAsync();
        ViewBag.Cursos = await _context.Cursos.OrderBy(c => c.Titulo).ToListAsync();

        var certificados = await query
            .OrderByDescending(c => c.DataEmissao)
            .ToListAsync();

        return View(certificados);
    }

    // GET: Certificados/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var certificado = await _certificadoService.GetCertificadoAsync(id.Value);
        if (certificado == null) return NotFound();

        return View(certificado);
    }

    // GET: Certificados/Validar
    [AllowAnonymous]
    public IActionResult Validar(string? codigo)
    {
        ViewBag.Codigo = codigo;
        return View();
    }

    // POST: Certificados/Validar
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Validar(string codigo, bool submit)
    {
        ViewBag.Codigo = codigo;

        if (string.IsNullOrEmpty(codigo))
        {
            ViewBag.Resultado = "erro";
            ViewBag.Mensagem = "Por favor, informe o código do certificado.";
            return View();
        }

        var certificado = await _certificadoService.GetCertificadoPorCodigoAsync(codigo);

        if (certificado == null)
        {
            ViewBag.Resultado = "erro";
            ViewBag.Mensagem = "Certificado não encontrado.";
        }
        else if (!certificado.Valido)
        {
            ViewBag.Resultado = "invalido";
            ViewBag.Mensagem = "Este certificado foi invalidado.";
            ViewBag.Certificado = certificado;
        }
        else
        {
            ViewBag.Resultado = "valido";
            ViewBag.Mensagem = "Certificado válido!";
            ViewBag.Certificado = certificado;
        }

        return View();
    }

    // GET: Certificados/Gerar
    public async Task<IActionResult> Gerar()
    {
        // Listar matrículas concluídas que ainda não têm certificado
        var matriculasConcluidas = await _context.Matriculas
            .Include(m => m.Aluno)
            .Include(m => m.Curso)
            .Where(m => m.Status == StatusMatricula.Concluido)
            .Where(m => !_context.Certificados.Any(c => c.AlunoId == m.AlunoId && c.CursoId == m.CursoId))
            .OrderByDescending(m => m.Data)
            .ToListAsync();

        return View(matriculasConcluidas);
    }

    // POST: Certificados/Gerar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Gerar(int alunoId, int cursoId)
    {
        var certificado = await _certificadoService.GerarCertificadoAsync(alunoId, cursoId);

        if (certificado == null)
        {
            TempData["ErrorMessage"] = "Não foi possível gerar o certificado. Verifique se a matrícula está concluída.";
            return RedirectToAction(nameof(Gerar));
        }

        TempData["SuccessMessage"] = $"Certificado gerado com sucesso! Código: {certificado.Codigo}";
        return RedirectToAction(nameof(Details), new { id = certificado.Id });
    }

    // GET: Certificados/Visualizar/5
    public async Task<IActionResult> Visualizar(int? id)
    {
        if (id == null) return NotFound();

        var certificado = await _certificadoService.GetCertificadoAsync(id.Value);
        if (certificado == null) return NotFound();

        return View(certificado);
    }

    // POST: Certificados/Invalidar/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Invalidar(int id)
    {
        var resultado = await _certificadoService.InvalidarCertificadoAsync(id);

        if (resultado)
            TempData["SuccessMessage"] = "Certificado invalidado com sucesso.";
        else
            TempData["ErrorMessage"] = "Não foi possível invalidar o certificado.";

        return RedirectToAction(nameof(Index));
    }
}
