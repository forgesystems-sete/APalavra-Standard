using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using APalavra.Application.Services;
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

    public ILookup<string?, PalavraEntidade> Agrupado { get; set; } = 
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

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

        foreach (var p in Palavras)
        {
            Contadores[p.Id] = await _curtida.ObterContagemAsync(palavraId: p.Id);
            Curtidas[p.Id] = await _curtida.VerificarCurtidaAsync(ip, palavraId: p.Id);
        }
    }

    public async Task<IActionResult> OnPostCurtirAsync(int palavraId)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        var userAgent = Request.Headers.UserAgent.ToString();
        
        await _curtida.ToggleAsync(ip, userAgent, palavraId, null);
        
        return RedirectToPage(new { busca = Busca });
    }
}
