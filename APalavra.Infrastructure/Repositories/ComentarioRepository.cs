using Microsoft.EntityFrameworkCore;
using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;
using APalavra.Infrastructure.Data;

namespace APalavra.Infrastructure.Repositories;

public class ComentarioRepository : IComentarioRepository
{
    private readonly AppDbContext _ctx;
    public ComentarioRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<List<Comentario>> ObterPorPalavraAsync(int palavraId) =>
        await _ctx.Comentarios
            .Where(c => c.PalavraId == palavraId && c.Status == StatusComentario.Aprovado)
            .Include(c => c.Respostas)
            .OrderByDescending(c => c.CriadoEm)
            .ToListAsync();

    public async Task<List<Comentario>> ObterPendentesAsync() =>
        await _ctx.Comentarios
            .Where(c => c.Status == StatusComentario.Pendente)
            .Include(c => c.Palavra)
            .OrderBy(c => c.CriadoEm)
            .ToListAsync();

    public async Task<Comentario?> ObterPorIdAsync(int id) =>
        await _ctx.Comentarios.FindAsync(id);

    public async Task<Comentario> AdicionarAsync(Comentario c) { _ctx.Comentarios.Add(c); await _ctx.SaveChangesAsync(); return c; }

    public async Task AprovarAsync(int id) {
        var c = await _ctx.Comentarios.FindAsync(id);
        if (c != null) { c.Status = StatusComentario.Aprovado; await _ctx.SaveChangesAsync(); }
    }

    public async Task RejeitarAsync(int id) {
        var c = await _ctx.Comentarios.FindAsync(id);
        if (c != null) { c.Status = StatusComentario.Rejeitado; await _ctx.SaveChangesAsync(); }
    }

    public async Task RemoverAsync(int id) {
        var c = await _ctx.Comentarios.FindAsync(id);
        if (c != null) { _ctx.Comentarios.Remove(c); await _ctx.SaveChangesAsync(); }
    }

    public async Task<bool> FixarAsync(int id) {
        var c = await _ctx.Comentarios.FindAsync(id);
        if (c == null) return false;
        c.Status = StatusComentario.Aprovado; // Aqui pode adicionar campo 'Fixado' se quiser
        await _ctx.SaveChangesAsync();
        return true;
    }
}
