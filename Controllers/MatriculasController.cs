using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlataformaEAD.Data;
using PlataformaEAD.Models;
using PlataformaEAD.Models.ViewModels;

namespace PlataformaEAD.Controllers;

[Authorize] // Exige login para acessar qualquer action deste controller
public class MatriculasController : Controller
{
    private readonly ApplicationDbContext _context;

    public MatriculasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Matriculas
    public async Task<IActionResult> Index(string? busca, string? status)
    {
        // Armazenar filtros para a view
        ViewData["FiltroBusca"] = busca;
        ViewData["FiltroStatus"] = status;

        var query = _context.Matriculas
            .Include(m => m.Aluno)
            .Include(m => m.Curso)
            .AsQueryable();

        // Filtro por busca (nome do aluno ou título do curso)
        if (!string.IsNullOrEmpty(busca))
        {
            query = query.Where(m => 
                (m.Aluno != null && m.Aluno.Nome.Contains(busca)) ||
                (m.Curso != null && m.Curso.Titulo.Contains(busca)));
        }

        // Filtro por status
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<StatusMatricula>(status, out var statusEnum))
        {
            query = query.Where(m => m.Status == statusEnum);
        }

        var matriculas = await query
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

        if (ModelState.IsValid)
        {
            var dataMatricula = DateTime.UtcNow;
            var cursosMatriculados = new List<string>();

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

                // Buscar o preço do curso
                var curso = await _context.Cursos.FindAsync(cursoId);
                if (curso == null)
                {
                    TempData["ErrorMessage"] = $"Curso com ID {cursoId} não encontrado.";
                    ViewBag.Alunos = new SelectList(await _context.Alunos.OrderBy(a => a.Nome).ToListAsync(), "Id", "Nome", model.AlunoId);
                    ViewBag.Cursos = await _context.Cursos.OrderBy(c => c.Titulo).ToListAsync();
                    return View(model);
                }

                // Aplicar desconto se informado (0-100%)
                var precoFinal = curso.PrecoBase;
                if (model.Desconto > 0 && model.Desconto <= 100)
                {
                    precoFinal = curso.PrecoBase * (1 - (model.Desconto / 100m));
                }

                var matricula = new Matricula
                {
                    AlunoId = model.AlunoId,
                    CursoId = cursoId,
                    Data = dataMatricula,
                    PrecoPago = precoFinal,
                    Status = StatusMatricula.Ativo, // Sempre inicia como Ativo
                    Progresso = 0, // Sempre inicia em 0%
                    NotaFinal = null // Nota não definida inicialmente
                };

                _context.Matriculas.Add(matricula);
                cursosMatriculados.Add(curso.Titulo);
            }

            await _context.SaveChangesAsync();
            
            var mensagem = cursosMatriculados.Count == 1 
                ? $"Matrícula no curso '{cursosMatriculados[0]}' criada com sucesso!"
                : $"{cursosMatriculados.Count} matrículas criadas com sucesso!";
            
            if (model.Desconto > 0)
            {
                mensagem += $" (Desconto de {model.Desconto}% aplicado)";
            }
            
            TempData["SuccessMessage"] = mensagem;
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
            CargaHoraria = matricula.Curso.CargaHoraria,
            PrecoPago = matricula.PrecoPago,
            PrecoOriginal = matricula.Curso.PrecoBase,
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

        // Buscar matrícula atual para validações
        var matriculaAtual = await _context.Matriculas
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);

        if (matriculaAtual == null)
        {
            return NotFound();
        }

        // REGRA 1: Matrícula cancelada não pode ser editada (exceto para reativar)
        if (matriculaAtual.Status == StatusMatricula.Cancelado && model.Status == StatusMatricula.Cancelado)
        {
            ModelState.AddModelError("Status", "Matrícula cancelada. Altere o status para Ativo para poder editar.");
        }

        // REGRA 2: Status Concluído exige Progresso = 100
        if (model.Status == StatusMatricula.Concluido && model.Progresso != 100)
        {
            ModelState.AddModelError("Status", "Para marcar como Concluído, o progresso deve ser 100%");
        }

        // REGRA 3: Concluído exige nota final
        if (model.Status == StatusMatricula.Concluido && !model.NotaFinal.HasValue)
        {
            ModelState.AddModelError("NotaFinal", "Para concluir, é necessário informar a nota final");
        }

        // REGRA 4: Nota final só pode ser definida se progresso >= 100 ou status Concluído
        if (model.NotaFinal.HasValue && model.Progresso < 100 && model.Status != StatusMatricula.Concluido)
        {
            ModelState.AddModelError("NotaFinal", "A nota final só pode ser definida quando o progresso for 100%");
        }

        // REGRA 5: Cancelar zera progresso e remove nota
        if (model.Status == StatusMatricula.Cancelado)
        {
            model.Progresso = matriculaAtual.Progresso; // Mantém o progresso para histórico
            model.NotaFinal = null; // Remove a nota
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
            model.CargaHoraria = matriculaReload.Curso.CargaHoraria;
            model.PrecoOriginal = matriculaReload.Curso.PrecoBase;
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
