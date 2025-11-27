using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaEAD.Data;
using PlataformaEAD.Models;

namespace PlataformaEAD.Controllers;

[Authorize] // Exige login para acessar qualquer action deste controller
public class AlunosController : Controller
{
    private readonly ApplicationDbContext _context;

    public AlunosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Alunos
    public async Task<IActionResult> Index(string searchString)
    {
        ViewData["CurrentFilter"] = searchString;

        var alunos = from a in _context.Alunos
                     select a;

        if (!string.IsNullOrEmpty(searchString))
        {
            alunos = alunos.Where(a => a.Nome.Contains(searchString) ||
                                       (a.Email != null && a.Email.Contains(searchString)));
        }

        return View(await alunos.OrderBy(a => a.Nome).ToListAsync());
    }

    // GET: Alunos/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var aluno = await _context.Alunos
            .Include(a => a.Matriculas)
                .ThenInclude(m => m.Curso)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (aluno == null)
        {
            return NotFound();
        }

        return View(aluno);
    }

    // GET: Alunos/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Alunos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nome,Email,Telefone")] Aluno aluno)
    {
        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(aluno);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Aluno criado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("Email", "Este email já está cadastrado.");
            }
        }
        return View(aluno);
    }

    // GET: Alunos/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var aluno = await _context.Alunos.FindAsync(id);
        if (aluno == null)
        {
            return NotFound();
        }
        return View(aluno);
    }

    // POST: Alunos/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Email,Telefone")] Aluno aluno)
    {
        if (id != aluno.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(aluno);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Aluno atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AlunoExists(aluno.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("Email", "Este email já está cadastrado.");
            }
        }
        return View(aluno);
    }

    // GET: Alunos/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var aluno = await _context.Alunos
            .Include(a => a.Matriculas)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (aluno == null)
        {
            return NotFound();
        }

        return View(aluno);
    }

    // POST: Alunos/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var aluno = await _context.Alunos
            .Include(a => a.Matriculas)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (aluno == null)
        {
            return NotFound();
        }

        if (aluno.Matriculas.Any())
        {
            TempData["ErrorMessage"] = "Não é possível excluir um aluno com matrículas.";
            return RedirectToAction(nameof(Index));
        }

        _context.Alunos.Remove(aluno);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Aluno excluído com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    private bool AlunoExists(int id)
    {
        return _context.Alunos.Any(e => e.Id == id);
    }
}
