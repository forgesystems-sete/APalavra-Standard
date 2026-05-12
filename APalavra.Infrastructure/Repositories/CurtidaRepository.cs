using Microsoft.EntityFrameworkCore;
using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;
using APalavra.Infrastructure.Data;

namespace APalavra.Infrastructure.Repositories;

public class CurtidaRepository : ICurtidaRepository
{
    private readonly AppDbContext _ctx;
    public CurtidaRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<int> ContarPorPalavraAsync(int palavraId) =>
        await _ctx.Curtidas.CountAsync(c => c.PalavraId == palavraId);

    public async Task<int> ContarPorComentarioAsync(int comentarioId) =>
        await _ctx.Curtidas.CountAsync(c => c.ComentarioId == comentarioId);

    public async Task<bool> VerificarAsync(string ip, int? palavraId, int? comentarioId) =>
        await _ctx.Curtidas.AnyAsync(c => c.IP == ip && c.PalavraId == palavraId && c.ComentarioId == comentarioId);

    public async Task<Curtida> AdicionarAsync(Curtida c) { _ctx.Curtidas.Add(c); await _ctx.SaveChangesAsync(); return c; }

    public async Task RemoverAsync(string ip, int? palavraId, int? comentarioId) {
        var c = await _ctx.Curtidas.FirstOrDefaultAsync(x => x.IP == ip && x.PalavraId == palavraId && x.ComentarioId == comentarioId);
        if (c != null) { _ctx.Curtidas.Remove(c); await _ctx.SaveChangesAsync(); }
    }
}
