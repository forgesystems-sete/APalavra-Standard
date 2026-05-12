using Microsoft.EntityFrameworkCore;
using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;
using APalavra.Infrastructure.Data;

namespace APalavra.Infrastructure.Repositories;

public class PalavraRepository : IPalavraRepository
{
    private readonly AppDbContext _ctx;
    public PalavraRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<Palavra?> ObterPorIdAsync(int id) =>
        await _ctx.Palavras
            .Include(p => p.Categoria)
            .Include(p => p.Autor)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<List<Palavra>> ObterTodasAsync() =>
        await _ctx.Palavras
            .Include(p => p.Categoria)
            .Include(p => p.Autor)
            .OrderByDescending(p => p.DataCriacao)
            .ToListAsync();

    public async Task<List<Palavra>> ObterPublicadasAsync() =>
        await _ctx.Palavras
            .Where(p => p.Publicado)
            .Include(p => p.Categoria)
            .Include(p => p.Autor)
            .OrderByDescending(p => p.DataCriacao)
            .ToListAsync();

    public async Task<List<Palavra>> BuscarAsync(string termo) =>
        await _ctx.Palavras
            .Where(p => p.Publicado &&
                        (p.Titulo.Contains(termo) || p.Conteudo.Contains(termo)))
            .Include(p => p.Categoria)
            .ToListAsync();

    public async Task<List<Palavra>> ObterPorCategoriaAsync(int categoriaId) =>
        await _ctx.Palavras
            .Where(p => p.Publicado && p.CategoriaId == categoriaId)
            .Include(p => p.Categoria)
            .ToListAsync();

    public async Task AdicionarAsync(Palavra p) { _ctx.Palavras.Add(p); await _ctx.SaveChangesAsync(); }
    public async Task AtualizarAsync(Palavra p) { _ctx.Palavras.Update(p); await _ctx.SaveChangesAsync(); }
    public async Task RemoverAsync(int id)
    {
        var p = await _ctx.Palavras.FindAsync(id);
        if (p != null) { _ctx.Palavras.Remove(p); await _ctx.SaveChangesAsync(); }
    }
}
