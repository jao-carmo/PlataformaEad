using PlataformaEAD.Data;
using PlataformaEAD.Models;

namespace PlataformaEAD.Services;

/// <summary>
/// Interface para o serviço de log de atividades
/// </summary>
public interface ILogService
{
    Task LogAsync(int? usuarioId, string nomeUsuario, TipoAcao tipoAcao, string descricao, 
        string? entidadeAfetada = null, int? entidadeId = null, string? enderecoIP = null, string? userAgent = null);
    Task<IEnumerable<LogAtividade>> GetLogsAsync(int quantidade = 100);
    Task<IEnumerable<LogAtividade>> GetLogsPorUsuarioAsync(int usuarioId, int quantidade = 50);
    Task<IEnumerable<LogAtividade>> GetLogsPorDataAsync(DateTime inicio, DateTime fim);
}

/// <summary>
/// Serviço para registrar atividades do sistema (auditoria)
/// </summary>
public class LogService : ILogService
{
    private readonly ApplicationDbContext _context;

    public LogService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(int? usuarioId, string nomeUsuario, TipoAcao tipoAcao, string descricao,
        string? entidadeAfetada = null, int? entidadeId = null, string? enderecoIP = null, string? userAgent = null)
    {
        var log = new LogAtividade
        {
            UsuarioId = usuarioId,
            NomeUsuario = nomeUsuario,
            TipoAcao = tipoAcao,
            Descricao = descricao,
            EntidadeAfetada = entidadeAfetada,
            EntidadeId = entidadeId,
            EnderecoIP = enderecoIP,
            UserAgent = userAgent,
            DataHora = DateTime.UtcNow
        };

        _context.LogsAtividade.Add(log);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<LogAtividade>> GetLogsAsync(int quantidade = 100)
    {
        return await Task.FromResult(
            _context.LogsAtividade
                .OrderByDescending(l => l.DataHora)
                .Take(quantidade)
                .ToList()
        );
    }

    public async Task<IEnumerable<LogAtividade>> GetLogsPorUsuarioAsync(int usuarioId, int quantidade = 50)
    {
        return await Task.FromResult(
            _context.LogsAtividade
                .Where(l => l.UsuarioId == usuarioId)
                .OrderByDescending(l => l.DataHora)
                .Take(quantidade)
                .ToList()
        );
    }

    public async Task<IEnumerable<LogAtividade>> GetLogsPorDataAsync(DateTime inicio, DateTime fim)
    {
        return await Task.FromResult(
            _context.LogsAtividade
                .Where(l => l.DataHora >= inicio && l.DataHora <= fim)
                .OrderByDescending(l => l.DataHora)
                .ToList()
        );
    }
}
