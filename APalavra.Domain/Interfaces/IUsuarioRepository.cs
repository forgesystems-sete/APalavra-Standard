using APalavra.Domain.Entities;

namespace APalavra.Domain.Interfaces;
public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorIdAsync(int id);
    Task<Usuario?> ObterPorEmailAsync(string email);
    Task<List<Usuario>> ObterTodosAsync();
    Task<Usuario> AdicionarAsync(Usuario usuario);
    Task<Usuario> AtualizarAsync(Usuario usuario);
    Task RemoverAsync(int id);
}
