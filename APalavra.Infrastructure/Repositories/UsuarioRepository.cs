using Microsoft.EntityFrameworkCore;
using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;
using APalavra.Infrastructure.Data;

namespace APalavra.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _ctx;
    public UsuarioRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<Usuario?> ObterPorIdAsync(int id) => await _ctx.Usuarios.FindAsync(id);
    public async Task<Usuario?> ObterPorEmailAsync(string email) =>
        await _ctx.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<List<Usuario>> ObterTodosAsync() =>
        await _ctx.Usuarios.OrderBy(u => u.Nome).ToListAsync();

    public async Task<Usuario> AdicionarAsync(Usuario u) { _ctx.Usuarios.Add(u); await _ctx.SaveChangesAsync(); return u; }
    public async Task<Usuario> AtualizarAsync(Usuario u) { _ctx.Usuarios.Update(u); await _ctx.SaveChangesAsync(); return u; }

    public async Task RemoverAsync(int id) {
        var u = await _ctx.Usuarios.FindAsync(id);
        if (u != null) { _ctx.Usuarios.Remove(u); await _ctx.SaveChangesAsync(); }
    }
}
