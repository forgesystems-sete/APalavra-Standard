using APalavra.Domain.Entities;

namespace APalavra.Domain.Interfaces;

public interface IPalavraRepository
{
    Task<Palavra?> ObterPorIdAsync(int id);
    Task<List<Palavra>> ObterTodasAsync();
    Task<List<Palavra>> ObterPublicadasAsync();
    Task<List<Palavra>> BuscarAsync(string termo);
    Task<List<Palavra>> ObterPorCategoriaAsync(int categoriaId);
    Task AdicionarAsync(Palavra palavra);
    Task AtualizarAsync(Palavra palavra);
    Task RemoverAsync(int id);
}
