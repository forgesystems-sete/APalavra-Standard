using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;

namespace APalavra.Web.Pages.Admin;

[Authorize(Roles = "Admin")]
public class CategoriasModel : PageModel
{
    private readonly ICategoriaRepository _repo;
    public IList<Categoria> Categorias { get; set; } = new List<Categoria>();
    [BindProperty] public string? NovaCategoria { get; set; }

    public CategoriasModel(ICategoriaRepository repo) => _repo = repo;

    public async Task OnGetAsync() => Categorias = await _repo.ObterTodasAsync();

    public async Task<IActionResult> OnPostAdicionarAsync()
    {
        if (!string.IsNullOrWhiteSpace(NovaCategoria))
            await _repo.AdicionarAsync(new Categoria { Nome = NovaCategoria.Trim() });
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRemoverAsync(int id)
    {
        await _repo.RemoverAsync(id);
        return RedirectToPage();
    }
}
