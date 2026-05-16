using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using APalavra.Application.Services;

namespace APalavra.Web.Pages.Admin;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly PalavraService _palavraService;
    private readonly CategoriaService _categoriaService;
    public int TotalPalavras { get; set; }
    public int TotalCategorias { get; set; }

    public IndexModel(PalavraService palavraService, CategoriaService categoriaService)
    {
        _palavraService = palavraService;
        _categoriaService = categoriaService;
    }

    public async Task OnGetAsync()
    {
        TotalPalavras = (await _palavraService.ObterTodasAsync()).Count;
        TotalCategorias = (await _categoriaService.ObterTodasAsync()).Count;
    }
}
