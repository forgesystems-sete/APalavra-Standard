using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;

namespace APalavra.Application.Services;

public class AuthService
{
    private readonly IUsuarioRepository _repo;

    public AuthService(IUsuarioRepository repo)
    {
        _repo = repo;
    }

    public async Task<Usuario?> ValidarLoginAsync(string email, string senha)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            return null;

        var usuario = await _repo.ObterPorEmailAsync(email.Trim().ToLower());
        if (usuario == null || !usuario.Ativo)
            return null;

        if (BCrypt.Net.BCrypt.Verify(senha, usuario.SenhaHash))
            return usuario;

        return null;
    }

    public async Task RegistrarAsync(string nome, string email, string senha, string papel)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new InvalidOperationException("Nome é obrigatório.");
        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidOperationException("E-mail é obrigatório.");
        if (string.IsNullOrWhiteSpace(senha) || senha.Length < 6)
            throw new InvalidOperationException("Senha deve ter pelo menos 6 caracteres.");

        var existente = await _repo.ObterPorEmailAsync(email.Trim().ToLower());
        if (existente != null)
            throw new InvalidOperationException("E-mail já cadastrado.");

        var usuario = new Usuario
        {
            Nome = nome.Trim(),
            Email = email.Trim().ToLower(),
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(senha),
            Papel = Enum.Parse<PapelUsuario>(papel),
            Ativo = true,
            CriadoEm = DateTime.UtcNow
        };

        await _repo.AdicionarAsync(usuario);
    }
}
