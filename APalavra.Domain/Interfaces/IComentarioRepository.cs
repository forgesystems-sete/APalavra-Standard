using APalavra.Domain.Entities;

namespace APalavra.Domain.Interfaces;
public interface IComentarioRepository
{
    Task<List<Comentario>> ObterPorPalavraAsync(int palavraId);
    Task<List<Comentario>> ObterPendentesAsync();
    Task<Comentario?> ObterPorIdAsync(int id);
    Task<Comentario> AdicionarAsync(Comentario comentario);
    Task AprovarAsync(int id);
    Task RejeitarAsync(int id);
    Task RemoverAsync(int id);
    Task<bool> FixarAsync(int id);
}
