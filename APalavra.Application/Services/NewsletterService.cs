using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;

namespace APalavra.Application.Services;

public class NewsletterService
{
    private readonly IInscritoNewsletterRepository _repo;
    private readonly IEmailSender _email;

    public NewsletterService(IInscritoNewsletterRepository repo, IEmailSender email)
    {
        _repo = repo;
        _email = email;
    }

    public async Task InscreverAsync(string email)
    {
        var existente = await _repo.ObterPorEmailAsync(email);
        if (existente != null) return;

        var token = Guid.NewGuid().ToString("N");
        var inscrito = new InscritoNewsletter
        {
            Email = email,
            TokenConfirmacao = token,
            Confirmado = false,
            Ativo = true
        };
        await _repo.AdicionarAsync(inscrito);

        var link = $"/newsletter/confirmar?token={token}";
        await _email.EnviarAsync(email, "Confirme sua inscrição",
            $"<p>Clique no link para confirmar: <a href='{link}'>confirmar</a></p>");
    }

    public async Task ConfirmarAsync(string token)
        => await _repo.ConfirmarAsync(token);

    public async Task RemoverAsync(string email)
        => await _repo.RemoverAsync(email);

    public async Task<List<InscritoNewsletter>> ObterAtivosAsync()
        => await _repo.ObterAtivosAsync();
}
