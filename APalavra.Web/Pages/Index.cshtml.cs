using APalavra.Application.Services;
using APalavra.Domain.Entities;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace APalavra.Web.Pages;

public class IndexModel : PageModel
{
    private readonly PalavraService _svc;

    public IndexModel(PalavraService svc) => _svc = svc;

    public List<APalavra.Domain.Entities.Palavra> UltimasPalavras { get; set; } = new();

    public async Task OnGetAsync()
    {
        UltimasPalavras = (await _svc.ObterPublicadasAsync())
            .OrderByDescending(p => p.DataCriacao)
            .Take(5)
            .ToList();
    }
}
