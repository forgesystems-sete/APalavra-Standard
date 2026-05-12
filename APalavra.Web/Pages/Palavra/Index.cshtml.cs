using APalavra.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PalavraEntidade = APalavra.Domain.Entities.Palavra;

namespace APalavra.Web.Pages.Palavra;

public class IndexModel : PageModel
{
    private readonly PalavraService _svc;
    private readonly CurtidaService _curtida;

    public IndexModel(PalavraService svc, CurtidaService curtida)
    {
        _svc = svc;
        _curtida = curtida;
    }

    [BindProperty(SupportsGet = true)]
    public string? Busca { get; set; }

    public ILookup<string, PalavraEntidade> Agrupado { get; set; } = 
        Enumerable.Empty<PalavraEntidade>().ToLookup(_ => string.Empty);

    public List<PalavraEntidade> Palavras { get; set; } = new();
    public Dictionary<int, int> Contadores { get; set; } = new();
    public Dictionary<int, bool> Curtidas { get; set; } = new();

    public async Task OnGetAsync()
    {
        Palavras = string.IsNullOrWhiteSpace(Busca)
            ? await _svc.ObterPublicadasAsync()
            : await _svc.BuscarAsync(Busca);

        Agrupado = Palavras.ToLookup(p => p.Categoria?.Nome ?? "Sem Categoria");

        foreach (var p in Palavras)
        {
            Contadores[p.Id] = 0;
            Curtidas[p.Id] = false;
        }
    }
}
