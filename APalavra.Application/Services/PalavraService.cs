using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;

namespace APalavra.Application.Services;

public class PalavraService
{
    private readonly IPalavraRepository _repo;
    private readonly IHtmlSanitizer _sanitizer;

    public PalavraService(IPalavraRepository repo, IHtmlSanitizer sanitizer)
    {
        _repo = repo;
        _sanitizer = sanitizer;
    }

    public async Task<List<Palavra>> ObterPublicadasAsync()
        => await _repo.ObterPublicadasAsync();

    public async Task<Palavra?> ObterPorIdAsync(int id)
        => await _repo.ObterPorIdAsync(id);

    public async Task<List<Palavra>> BuscarAsync(string termo)
        => await _repo.BuscarAsync(termo);

    public async Task<List<Palavra>> ObterPorCategoriaAsync(int categoriaId)
        => await _repo.ObterPorCategoriaAsync(categoriaId);

    public async Task SalvarAsync(Palavra palavra)
    {
        palavra.Conteudo = _sanitizer.Sanitizar(palavra.Conteudo);
        if (palavra.Id == 0)
            await _repo.AdicionarAsync(palavra);
        else
            await _repo.AtualizarAsync(palavra);
    }

    public async Task RemoverAsync(int id)
        => await _repo.RemoverAsync(id);
}
