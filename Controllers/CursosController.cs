using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlataformaEAD.Data;
using PlataformaEAD.Models;

namespace PlataformaEAD.Controllers;

[Authorize] // Exige login para acessar qualquer action deste controller
public class CursosController : Controller
{
    private readonly ApplicationDbContext _context;

    public CursosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Cursos
    public async Task<IActionResult> Index(string searchString, int? categoriaId, NivelCurso? nivel, bool? ativo)
    {
        ViewData["CurrentFilter"] = searchString;
        ViewBag.Categorias = await _context.Categorias.Where(c => c.Ativo).OrderBy(c => c.Nome).ToListAsync();
        ViewBag.CategoriaId = categoriaId;
        ViewBag.Nivel = nivel;
        ViewBag.Ativo = ativo;

        var cursos = _context.Cursos
            .Include(c => c.Categoria)
            .Include(c => c.Matriculas)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            cursos = cursos.Where(c => c.Titulo.Contains(searchString) ||
                                      (c.Descricao != null && c.Descricao.Contains(searchString)) ||
                                      (c.Instrutor != null && c.Instrutor.Contains(searchString)));
        }

        if (categoriaId.HasValue)
            cursos = cursos.Where(c => c.CategoriaId == categoriaId.Value);

        if (nivel.HasValue)
            cursos = cursos.Where(c => c.Nivel == nivel.Value);

        if (ativo.HasValue)
            cursos = cursos.Where(c => c.Ativo == ativo.Value);

        return View(await cursos.OrderBy(c => c.Titulo).ToListAsync());
    }

    // GET: Cursos/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var curso = await _context.Cursos
            .Include(c => c.Categoria)
            .Include(c => c.Matriculas)
                .ThenInclude(m => m.Aluno)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (curso == null)
        {
            return NotFound();
        }

        return View(curso);
    }

    // GET: Cursos/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.Categorias = new SelectList(await _context.Categorias.Where(c => c.Ativo).OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome");
        return View();
    }

    // POST: Cursos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Titulo,Descricao,PrecoBase,CargaHoraria,CategoriaId,Nivel,Instrutor,NumeroModulos,Ativo")] Curso curso)
    {
        if (ModelState.IsValid)
        {
            curso.DataCriacao = DateTime.UtcNow;
            _context.Add(curso);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Curso criado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Categorias = new SelectList(await _context.Categorias.Where(c => c.Ativo).OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome", curso.CategoriaId);
        return View(curso);
    }

    // GET: Cursos/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var curso = await _context.Cursos.FindAsync(id);
        if (curso == null)
        {
            return NotFound();
        }
        ViewBag.Categorias = new SelectList(await _context.Categorias.Where(c => c.Ativo).OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome", curso.CategoriaId);
        return View(curso);
    }

    // POST: Cursos/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Titulo,Descricao,PrecoBase,CargaHoraria,CategoriaId,Nivel,Instrutor,NumeroModulos,Ativo,DataCriacao")] Curso curso)
    {
        if (id != curso.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(curso);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Curso atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CursoExists(curso.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }
        ViewBag.Categorias = new SelectList(await _context.Categorias.Where(c => c.Ativo).OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome", curso.CategoriaId);
        return View(curso);
    }

    // GET: Cursos/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var curso = await _context.Cursos
            .Include(c => c.Matriculas)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (curso == null)
        {
            return NotFound();
        }

        return View(curso);
    }

    // POST: Cursos/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var curso = await _context.Cursos
            .Include(c => c.Matriculas)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (curso == null)
        {
            return NotFound();
        }

        if (curso.Matriculas.Any())
        {
            TempData["ErrorMessage"] = "Não é possível excluir um curso com matrículas.";
            return RedirectToAction(nameof(Index));
        }

        _context.Cursos.Remove(curso);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Curso excluído com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    private bool CursoExists(int id)
    {
        return _context.Cursos.Any(e => e.Id == id);
    }
}
