using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using APalavra.Application.Services;
using APalavra.Domain.Entities;

namespace APalavra.Web.Pages.Admin.Categorias;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly CategoriaService _svc;
    public List<Categoria> Categorias { get; set; } = new();
    [TempData] public string? Mensagem { get; set; }

    public IndexModel(CategoriaService svc) => _svc = svc;

    public async Task OnGetAsync() => Categorias = await _svc.ObterTodasAsync();

    public async Task<IActionResult> OnPostExcluirAsync(int id)
    {
        await _svc.RemoverAsync(id);
        Mensagem = "🗑️ Categoria removida.";
        return RedirectToPage();
    }
}
