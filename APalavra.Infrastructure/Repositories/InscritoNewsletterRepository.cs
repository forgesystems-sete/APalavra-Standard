using Microsoft.EntityFrameworkCore;
using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;
using APalavra.Infrastructure.Data;

namespace APalavra.Infrastructure.Repositories;

public class InscritoNewsletterRepository : IInscritoNewsletterRepository
{
    private readonly AppDbContext _ctx;
    public InscritoNewsletterRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<List<InscritoNewsletter>> ObterAtivosAsync() =>
        await _ctx.InscritosNewsletter.Where(i => i.Ativo).ToListAsync();

    public async Task<InscritoNewsletter?> ObterPorEmailAsync(string email) =>
        await _ctx.InscritosNewsletter.FirstOrDefaultAsync(i => i.Email == email);

    public async Task<InscritoNewsletter> AdicionarAsync(InscritoNewsletter i) { _ctx.InscritosNewsletter.Add(i); await _ctx.SaveChangesAsync(); return i; }

    public async Task ConfirmarAsync(string token) {
        var i = await _ctx.InscritosNewsletter.FirstOrDefaultAsync(x => x.TokenConfirmacao == token);
        if (i != null) { i.Confirmado = true; i.Ativo = true; await _ctx.SaveChangesAsync(); }
    }

    public async Task RemoverAsync(string email) {
        var i = await _ctx.InscritosNewsletter.FirstOrDefaultAsync(x => x.Email == email);
        if (i != null) { _ctx.InscritosNewsletter.Remove(i); await _ctx.SaveChangesAsync(); }
    }
}
