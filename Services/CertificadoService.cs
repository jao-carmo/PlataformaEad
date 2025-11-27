using Microsoft.EntityFrameworkCore;
using PlataformaEAD.Data;
using PlataformaEAD.Models;

namespace PlataformaEAD.Services;

/// <summary>
/// Interface para o serviço de certificados
/// </summary>
public interface ICertificadoService
{
    Task<Certificado?> GerarCertificadoAsync(int alunoId, int cursoId);
    Task<Certificado?> GetCertificadoAsync(int id);
    Task<Certificado?> GetCertificadoPorCodigoAsync(string codigo);
    Task<IEnumerable<Certificado>> GetCertificadosPorAlunoAsync(int alunoId);
    Task<IEnumerable<Certificado>> GetCertificadosPorCursoAsync(int cursoId);
    Task<bool> ValidarCertificadoAsync(string codigo);
    Task<bool> InvalidarCertificadoAsync(int id);
    string GerarCodigoCertificado();
}

/// <summary>
/// Serviço para geração e validação de certificados
/// </summary>
public class CertificadoService : ICertificadoService
{
    private readonly ApplicationDbContext _context;

    public CertificadoService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Certificado?> GerarCertificadoAsync(int alunoId, int cursoId)
    {
        // Verificar se a matrícula existe e está concluída
        var matricula = await _context.Matriculas
            .Include(m => m.Aluno)
            .Include(m => m.Curso)
            .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);

        if (matricula == null || matricula.Status != StatusMatricula.Concluido)
            return null;

        // Verificar se já existe certificado
        var certificadoExistente = await _context.Certificados
            .FirstOrDefaultAsync(c => c.AlunoId == alunoId && c.CursoId == cursoId);

        if (certificadoExistente != null)
            return certificadoExistente;

        // Criar novo certificado
        var certificado = new Certificado
        {
            AlunoId = alunoId,
            CursoId = cursoId,
            Codigo = GerarCodigoCertificado(),
            DataEmissao = DateTime.UtcNow,
            NotaFinal = matricula.NotaFinal ?? 0,
            CargaHoraria = matricula.Curso.CargaHoraria,
            Valido = true
        };

        _context.Certificados.Add(certificado);
        await _context.SaveChangesAsync();

        return certificado;
    }

    public async Task<Certificado?> GetCertificadoAsync(int id)
    {
        return await _context.Certificados
            .Include(c => c.Aluno)
            .Include(c => c.Curso)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Certificado?> GetCertificadoPorCodigoAsync(string codigo)
    {
        return await _context.Certificados
            .Include(c => c.Aluno)
            .Include(c => c.Curso)
            .FirstOrDefaultAsync(c => c.Codigo == codigo);
    }

    public async Task<IEnumerable<Certificado>> GetCertificadosPorAlunoAsync(int alunoId)
    {
        return await _context.Certificados
            .Include(c => c.Curso)
            .Where(c => c.AlunoId == alunoId)
            .OrderByDescending(c => c.DataEmissao)
            .ToListAsync();
    }

    public async Task<IEnumerable<Certificado>> GetCertificadosPorCursoAsync(int cursoId)
    {
        return await _context.Certificados
            .Include(c => c.Aluno)
            .Where(c => c.CursoId == cursoId)
            .OrderByDescending(c => c.DataEmissao)
            .ToListAsync();
    }

    public async Task<bool> ValidarCertificadoAsync(string codigo)
    {
        var certificado = await _context.Certificados
            .FirstOrDefaultAsync(c => c.Codigo == codigo);

        return certificado?.Valido ?? false;
    }

    public async Task<bool> InvalidarCertificadoAsync(int id)
    {
        var certificado = await _context.Certificados.FindAsync(id);
        if (certificado == null)
            return false;

        certificado.Valido = false;
        await _context.SaveChangesAsync();
        return true;
    }

    public string GerarCodigoCertificado()
    {
        // Formato: CERT-YYYYMMDD-XXXXXXXX
        var data = DateTime.UtcNow.ToString("yyyyMMdd");
        var random = Guid.NewGuid().ToString("N")[..8].ToUpper();
        return $"CERT-{data}-{random}";
    }
}
