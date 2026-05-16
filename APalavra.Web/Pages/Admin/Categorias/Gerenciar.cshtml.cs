using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using APalavra.Application.Services;
using APalavra.Domain.Entities;

namespace APalavra.Web.Pages.Admin.Categorias;

[Authorize(Roles = "Admin")]
public class GerenciarModel : PageModel
{
    private readonly CategoriaService _svc;
    public GerenciarModel(CategoriaService svc) => _svc = svc;

    [BindProperty] public Categoria Categoria { get; set; } = new();
    [TempData] public string? Erro { get; set; }

    public async Task OnGetAsync(int? id)
    {
        if (id.HasValue)
        {
            var existente = await _svc.ObterPorIdAsync(id.Value);
            if (existente != null) Categoria = existente;
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        try
        {
            if (string.IsNullOrWhiteSpace(Categoria.Slug))
                Categoria.Slug = Categoria.Nome.ToLowerInvariant().Replace(" ", "-");
            await _svc.SalvarAsync(Categoria);
            TempData["Mensagem"] = Categoria.Id == 0 ? "✅ Categoria criada!" : "✅ Categoria atualizada!";
            return RedirectToPage("Index");
        }
        catch (Exception ex)
        {
            Erro = $"❌ Erro: {ex.Message}";
            return Page();
        }
    }
}
