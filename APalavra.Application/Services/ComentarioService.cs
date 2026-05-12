using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;

namespace APalavra.Application.Services;

public class ComentarioService
{
    private readonly IComentarioRepository _repo;
    private readonly IHtmlSanitizer _sanitizer;

    public ComentarioService(IComentarioRepository repo, IHtmlSanitizer sanitizer)
    {
        _repo = repo;
        _sanitizer = sanitizer;
    }

    public async Task<List<Comentario>> ObterPorPalavraAsync(int palavraId)
        => await _repo.ObterPorPalavraAsync(palavraId);

    public async Task<List<Comentario>> ObterPendentesAsync()
        => await _repo.ObterPendentesAsync();

    public async Task AdicionarAsync(Comentario comentario)
    {
        comentario.Conteudo = _sanitizer.Sanitizar(comentario.Conteudo);
        await _repo.AdicionarAsync(comentario);
    }

    public async Task AprovarAsync(int id) => await _repo.AprovarAsync(id);
    public async Task RejeitarAsync(int id) => await _repo.RejeitarAsync(id);
    public async Task RemoverAsync(int id) => await _repo.RemoverAsync(id);
    public async Task<bool> FixarAsync(int id) => await _repo.FixarAsync(id);
}
