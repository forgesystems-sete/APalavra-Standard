using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;

namespace APalavra.Application.Services;

public class CategoriaService
{
    private readonly ICategoriaRepository _repo;

    public CategoriaService(ICategoriaRepository repo) => _repo = repo;

    public async Task<List<Categoria>> ObterTodasAsync()
        => await _repo.ObterTodasAsync();

    public async Task<Categoria?> ObterPorIdAsync(int id)
        => await _repo.ObterPorIdAsync(id);

    public async Task<Categoria> SalvarAsync(Categoria categoria)
    {
        if (categoria.Id == 0)
        {
            if (string.IsNullOrWhiteSpace(categoria.Slug))
                categoria.Slug = categoria.Nome.ToLowerInvariant().Replace(" ", "-");
            return await _repo.AdicionarAsync(categoria);
        }
        return await _repo.AtualizarAsync(categoria);
    }

    public async Task RemoverAsync(int id)
        => await _repo.RemoverAsync(id);
}
