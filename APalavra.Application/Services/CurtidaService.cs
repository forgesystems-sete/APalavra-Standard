using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;

namespace APalavra.Application.Services;

public class CurtidaService
{
    private readonly ICurtidaRepository _repo;

    public CurtidaService(ICurtidaRepository repo) => _repo = repo;

    public async Task<(int count, bool liked)> ToggleAsync(string ip, string? userAgent, int? palavraId, int? comentarioId)
    {
        var liked = await _repo.VerificarAsync(ip, palavraId, comentarioId);
        if (liked)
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

        int count = palavraId.HasValue
            ? await _repo.ContarPorPalavraAsync(palavraId.Value)
            : await _repo.ContarPorComentarioAsync(comentarioId!.Value);

        return (count, !liked);
    }
}
