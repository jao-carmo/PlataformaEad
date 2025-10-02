using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlataformaEAD.Data;
using PlataformaEAD.Models;
using PlataformaEAD.Models.ViewModels;

namespace PlataformaEAD.Controllers;

public class MatriculasController : Controller
{
    private readonly ApplicationDbContext _context;

    public MatriculasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Matriculas
    public async Task<IActionResult> Index()
    {
        var matriculas = await _context.Matriculas
            .Include(m => m.Aluno)
            .Include(m => m.Curso)
            .OrderByDescending(m => m.Data)
            .ToListAsync();

        return View(matriculas);
    }

    // GET: Matriculas/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.Alunos = new SelectList(await _context.Alunos.OrderBy(a => a.Nome).ToListAsync(), "Id", "Nome");
        ViewBag.Cursos = await _context.Cursos.OrderBy(c => c.Titulo).ToListAsync();
        return View();
    }

    // POST: Matriculas/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MatriculaViewModel model)
    {
        if (model.CursoIds == null || !model.CursoIds.Any())
        {
            ModelState.AddModelError("CursoIds", "Selecione pelo menos um curso");
        }

        // Validação: Status Concluído exige Progresso = 100
        if (model.Status == StatusMatricula.Concluido && model.Progresso != 100)
        {
            ModelState.AddModelError("Status", "Para marcar como Concluído, o progresso deve ser 100%");
        }

        if (ModelState.IsValid)
        {
            var dataMatricula = DateTime.UtcNow;

            foreach (var cursoId in model.CursoIds)
            {
                // Verificar se já existe matrícula
                var matriculaExistente = await _context.Matriculas
                    .FirstOrDefaultAsync(m => m.AlunoId == model.AlunoId && m.CursoId == cursoId);

                if (matriculaExistente != null)
                {
                    TempData["ErrorMessage"] = $"O aluno já está matriculado em um ou mais cursos selecionados.";
                    ViewBag.Alunos = new SelectList(await _context.Alunos.OrderBy(a => a.Nome).ToListAsync(), "Id", "Nome", model.AlunoId);
                    ViewBag.Cursos = await _context.Cursos.OrderBy(c => c.Titulo).ToListAsync();
                    return View(model);
                }

                var matricula = new Matricula
                {
                    AlunoId = model.AlunoId,
                    CursoId = cursoId,
                    Data = dataMatricula,
                    PrecoPago = model.PrecoPago,
                    Status = model.Status,
                    Progresso = model.Progresso,
                    NotaFinal = model.NotaFinal
                };

                _context.Matriculas.Add(matricula);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Matrícula(s) criada(s) com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Alunos = new SelectList(await _context.Alunos.OrderBy(a => a.Nome).ToListAsync(), "Id", "Nome", model.AlunoId);
        ViewBag.Cursos = await _context.Cursos.OrderBy(c => c.Titulo).ToListAsync();
        return View(model);
    }

    // GET: Matriculas/Edit/5/10
    public async Task<IActionResult> Edit(int? alunoId, int? cursoId)
    {
        if (alunoId == null || cursoId == null)
        {
            return NotFound();
        }

        var matricula = await _context.Matriculas
            .Include(m => m.Aluno)
            .Include(m => m.Curso)
            .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);

        if (matricula == null)
        {
            return NotFound();
        }

        var viewModel = new EditarMatriculaViewModel
        {
            AlunoId = matricula.AlunoId,
            CursoId = matricula.CursoId,
            AlunoNome = matricula.Aluno.Nome,
            CursoTitulo = matricula.Curso.Titulo,
            PrecoPago = matricula.PrecoPago,
            Status = matricula.Status,
            Progresso = matricula.Progresso,
            NotaFinal = matricula.NotaFinal,
            Data = matricula.Data
        };

        return View(viewModel);
    }

    // POST: Matriculas/Edit/5/10
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int alunoId, int cursoId, EditarMatriculaViewModel model)
    {
        if (alunoId != model.AlunoId || cursoId != model.CursoId)
        {
            return NotFound();
        }

        // Validação: Status Concluído exige Progresso = 100
        if (model.Status == StatusMatricula.Concluido && model.Progresso != 100)
        {
            ModelState.AddModelError("Status", "Para marcar como Concluído, o progresso deve ser 100%");
        }

        if (ModelState.IsValid)
        {
            try
            {
                var matricula = await _context.Matriculas
                    .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);

                if (matricula == null)
                {
                    return NotFound();
                }

                matricula.PrecoPago = model.PrecoPago;
                matricula.Status = model.Status;
                matricula.Progresso = model.Progresso;
                matricula.NotaFinal = model.NotaFinal;

                _context.Update(matricula);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Matrícula atualizada com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MatriculaExists(model.AlunoId, model.CursoId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }

        // Recarregar os dados para exibição
        var matriculaReload = await _context.Matriculas
            .Include(m => m.Aluno)
            .Include(m => m.Curso)
            .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);

        if (matriculaReload != null)
        {
            model.AlunoNome = matriculaReload.Aluno.Nome;
            model.CursoTitulo = matriculaReload.Curso.Titulo;
            model.Data = matriculaReload.Data;
        }

        return View(model);
    }

    // GET: Matriculas/Delete/5/10
    public async Task<IActionResult> Delete(int? alunoId, int? cursoId)
    {
        if (alunoId == null || cursoId == null)
        {
            return NotFound();
        }

        var matricula = await _context.Matriculas
            .Include(m => m.Aluno)
            .Include(m => m.Curso)
            .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);

        if (matricula == null)
        {
            return NotFound();
        }

        return View(matricula);
    }

    // POST: Matriculas/Delete/5/10
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int alunoId, int cursoId)
    {
        var matricula = await _context.Matriculas
            .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);

        if (matricula == null)
        {
            return NotFound();
        }

        _context.Matriculas.Remove(matricula);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Matrícula excluída com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    private bool MatriculaExists(int alunoId, int cursoId)
    {
        return _context.Matriculas.Any(e => e.AlunoId == alunoId && e.CursoId == cursoId);
    }
}
