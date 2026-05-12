using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using APalavra.Domain.Entities;
using APalavra.Application.Services;

namespace APalavra.Web.Pages.Admin;

[Authorize(Roles = "Admin,Editor")]
public class IndexModel : PageModel
{
    private readonly PalavraService _svc;

    public IndexModel(PalavraService svc) => _svc = svc;

    public int TotalPalavras { get; set; }
    public int TotalCategorias { get; set; }
    public int ComentariosPendentes { get; set; }
    public List<APalavra.Domain.Entities.Palavra> UltimasPalavras { get; set; } = new();

    public async Task OnGetAsync()
    {
        var todas = await _svc.ObterPublicadasAsync();
        TotalPalavras = todas.Count;
        UltimasPalavras = todas.OrderByDescending(p => p.DataCriacao).Take(5).ToList();
        TotalCategorias = todas.Select(p => p.Categoria?.Nome).Distinct().Count();
        ComentariosPendentes = 0; // integrar com ComentarioService
    }
}
