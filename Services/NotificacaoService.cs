using Microsoft.EntityFrameworkCore;
using PlataformaEAD.Data;
using PlataformaEAD.Models;

namespace PlataformaEAD.Services;

/// <summary>
/// Interface para o serviço de notificações
/// </summary>
public interface INotificacaoService
{
    Task<List<Notificacao>> ObterNotificacoesDoUsuarioAsync(int usuarioId, bool apenasNaoLidas = false);
    Task<int> ContarNaoLidasAsync(int usuarioId);
    Task<Notificacao?> ObterPorIdAsync(int id);
    Task CriarNotificacaoAsync(int usuarioId, string titulo, string mensagem, TipoNotificacao tipo, string? link = null);
    Task MarcarComoLidaAsync(int id);
    Task MarcarTodasComoLidasAsync(int usuarioId);
    Task ExcluirAsync(int id);
    Task ExcluirTodasAsync(int usuarioId);
    Task NotificarNovaMatriculaAsync(int usuarioId, string nomeAluno, string nomeCurso, int matriculaId);
    Task NotificarCursoConcluido(int usuarioId, string nomeAluno, string nomeCurso);
    Task NotificarCertificadoGerado(int usuarioId, string nomeAluno, string nomeCurso, string codigoCertificado);
}

/// <summary>
/// Implementação do serviço de notificações
/// </summary>
public class NotificacaoService : INotificacaoService
{
    private readonly ApplicationDbContext _context;

    public NotificacaoService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Notificacao>> ObterNotificacoesDoUsuarioAsync(int usuarioId, bool apenasNaoLidas = false)
    {
        var query = _context.Notificacoes
            .Where(n => n.UsuarioId == usuarioId);

        if (apenasNaoLidas)
        {
            query = query.Where(n => !n.Lida);
        }

        return await query
            .OrderByDescending(n => n.DataCriacao)
            .Take(50) // Limite de 50 notificações
            .ToListAsync();
    }

    public async Task<int> ContarNaoLidasAsync(int usuarioId)
    {
        return await _context.Notificacoes
            .CountAsync(n => n.UsuarioId == usuarioId && !n.Lida);
    }

    public async Task<Notificacao?> ObterPorIdAsync(int id)
    {
        return await _context.Notificacoes.FindAsync(id);
    }

    public async Task CriarNotificacaoAsync(int usuarioId, string titulo, string mensagem, TipoNotificacao tipo, string? link = null)
    {
        var notificacao = new Notificacao
        {
            UsuarioId = usuarioId,
            Titulo = titulo,
            Mensagem = mensagem,
            Tipo = tipo,
            Link = link,
            Lida = false,
            DataCriacao = DateTime.UtcNow
        };

        _context.Notificacoes.Add(notificacao);
        await _context.SaveChangesAsync();
    }

    public async Task MarcarComoLidaAsync(int id)
    {
        var notificacao = await _context.Notificacoes.FindAsync(id);
        if (notificacao != null && !notificacao.Lida)
        {
            notificacao.Lida = true;
            notificacao.DataLeitura = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task MarcarTodasComoLidasAsync(int usuarioId)
    {
        var notificacoesNaoLidas = await _context.Notificacoes
            .Where(n => n.UsuarioId == usuarioId && !n.Lida)
            .ToListAsync();

        foreach (var notificacao in notificacoesNaoLidas)
        {
            notificacao.Lida = true;
            notificacao.DataLeitura = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    public async Task ExcluirAsync(int id)
    {
        var notificacao = await _context.Notificacoes.FindAsync(id);
        if (notificacao != null)
        {
            _context.Notificacoes.Remove(notificacao);
            await _context.SaveChangesAsync();
        }
    }

    public async Task ExcluirTodasAsync(int usuarioId)
    {
        var notificacoes = await _context.Notificacoes
            .Where(n => n.UsuarioId == usuarioId)
            .ToListAsync();

        _context.Notificacoes.RemoveRange(notificacoes);
        await _context.SaveChangesAsync();
    }

    public async Task NotificarNovaMatriculaAsync(int usuarioId, string nomeAluno, string nomeCurso, int matriculaId)
    {
        await CriarNotificacaoAsync(
            usuarioId,
            "Nova Matrícula Realizada",
            $"O aluno {nomeAluno} foi matriculado no curso {nomeCurso}.",
            TipoNotificacao.NovaMatricula,
            $"/Matriculas/Edit/{matriculaId}"
        );
    }

    public async Task NotificarCursoConcluido(int usuarioId, string nomeAluno, string nomeCurso)
    {
        await CriarNotificacaoAsync(
            usuarioId,
            "Curso Concluído",
            $"O aluno {nomeAluno} concluiu o curso {nomeCurso}.",
            TipoNotificacao.CursoConcluido,
            "/Relatorios/AlunosDestaque"
        );
    }

    public async Task NotificarCertificadoGerado(int usuarioId, string nomeAluno, string nomeCurso, string codigoCertificado)
    {
        await CriarNotificacaoAsync(
            usuarioId,
            "Certificado Gerado",
            $"Certificado gerado para {nomeAluno} no curso {nomeCurso}. Código: {codigoCertificado}",
            TipoNotificacao.CertificadoGerado,
            $"/Certificados/Validar?codigo={codigoCertificado}"
        );
    }
}
