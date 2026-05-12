using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;

namespace APalavra.Application.Services;

public class AuthService
{
    private readonly IUsuarioRepository _repo;

    public AuthService(IUsuarioRepository repo) => _repo = repo;

    public async Task<Usuario?> ValidarLoginAsync(string email, string senha)
    {
        var usuario = await _repo.ObterPorEmailAsync(email);
        if (usuario == null || !usuario.Ativo) return null;
        if (!BCrypt.Net.BCrypt.Verify(senha, usuario.SenhaHash)) return null;
        return usuario;
    }
}
