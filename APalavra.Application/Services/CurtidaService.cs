using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;

namespace APalavra.Application.Services;

public class CurtidaService
{
    private readonly ICurtidaRepository _repo;

    public CurtidaService(ICurtidaRepository repo) => _repo = repo;

    public async Task<int> ObterContagemAsync(int? palavraId = null, int? comentarioId = null)
    {
        if (palavraId.HasValue)
            return await _repo.ContarPorPalavraAsync(palavraId.Value);
        if (comentarioId.HasValue)
            return await _repo.ContarPorComentarioAsync(comentarioId.Value);
        return 0;
    }

    public async Task<bool> VerificarCurtidaAsync(string ip, int? palavraId = null, int? comentarioId = null)
    {
        return await _repo.VerificarAsync(ip, palavraId, comentarioId);
    }

    public async Task<(int count, bool curtiu)> ToggleAsync(string ip, string? userAgent, int? palavraId, int? comentarioId)
    {
        bool jaCurtiu = await _repo.VerificarAsync(ip, palavraId, comentarioId);
        
        if (jaCurtiu)
        {
            await _repo.RemoverAsync(ip, palavraId, comentarioId);
        }
        else
        {
            await _repo.AdicionarAsync(new Curtida
            {
                IP = ip,
                UserAgent = userAgent,
                PalavraId = palavraId,
                ComentarioId = comentarioId
            });
        }

        int count = await ObterContagemAsync(palavraId, comentarioId);
        return (count, !jaCurtiu);
    }
}
