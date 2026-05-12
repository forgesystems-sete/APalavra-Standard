using Microsoft.EntityFrameworkCore;
using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;
using APalavra.Infrastructure.Data;

namespace APalavra.Infrastructure.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _ctx;
    public CategoriaRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<Categoria?> ObterPorIdAsync(int id) =>
        await _ctx.Categorias.FindAsync(id);

    public async Task<List<Categoria>> ObterTodasAsync() =>
        await _ctx.Categorias.OrderBy(c => c.Nome).ToListAsync();

    public async Task<Categoria> AdicionarAsync(Categoria c) { _ctx.Categorias.Add(c); await _ctx.SaveChangesAsync(); return c; }
    public async Task<Categoria> AtualizarAsync(Categoria c) { _ctx.Categorias.Update(c); await _ctx.SaveChangesAsync(); return c; }

    public async Task RemoverAsync(int id) {
        var c = await _ctx.Categorias.FindAsync(id);
        if (c != null) { _ctx.Categorias.Remove(c); await _ctx.SaveChangesAsync(); }
    }

    public async Task<bool> ExisteAsync(string nome) =>
        await _ctx.Categorias.AnyAsync(c => c.Nome == nome);
}
