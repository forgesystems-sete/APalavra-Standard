using APalavra.Domain.Entities;

namespace APalavra.Domain.Interfaces;
public interface IInscritoNewsletterRepository
{
    Task<List<InscritoNewsletter>> ObterAtivosAsync();
    Task<InscritoNewsletter?> ObterPorEmailAsync(string email);
    Task<InscritoNewsletter> AdicionarAsync(InscritoNewsletter inscrito);
    Task ConfirmarAsync(string token);
    Task RemoverAsync(string email);
}
