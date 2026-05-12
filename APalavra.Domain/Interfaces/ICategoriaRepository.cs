using APalavra.Domain.Entities;

namespace APalavra.Domain.Interfaces;
public interface ICategoriaRepository
{
    Task<Categoria?> ObterPorIdAsync(int id);
    Task<List<Categoria>> ObterTodasAsync();
    Task<Categoria> AdicionarAsync(Categoria categoria);
    Task<Categoria> AtualizarAsync(Categoria categoria);
    Task RemoverAsync(int id);
    Task<bool> ExisteAsync(string nome);
}
