using APalavra.Domain.Entities;

namespace APalavra.Domain.Interfaces;
public interface ICurtidaRepository
{
    Task<int> ContarPorPalavraAsync(int palavraId);
    Task<int> ContarPorComentarioAsync(int comentarioId);
    Task<bool> VerificarAsync(string ip, int? palavraId, int? comentarioId);
    Task<Curtida> AdicionarAsync(Curtida curtida);
    Task RemoverAsync(string ip, int? palavraId, int? comentarioId);
}
