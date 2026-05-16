using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using APalavra.Application.Services;
using PalavraEntidade = APalavra.Domain.Entities.Palavra;

namespace APalavra.Web.Pages.Admin.Palavras;

[Authorize(Roles = "Admin,Editor")]
public class GerenciarModel : PageModel
{
    private readonly PalavraService _svc;
    private readonly CategoriaService _catSvc;

    public GerenciarModel(PalavraService svc, CategoriaService catSvc)
    {
        _svc = svc;
        _catSvc = catSvc;
    }

    [BindProperty] public PalavraEntidade Palavra { get; set; } = new();
    public List<SelectListItem> Categorias { get; set; } = new();
    [TempData] public string? Erro { get; set; }
    public bool Editando { get; set; }

    public async Task OnGetAsync(int? id)
    {
        var cats = await _catSvc.ObterTodasAsync();
        Categorias = cats.Select(c => new SelectListItem(c.Nome, c.Id.ToString())).ToList();

        if (id.HasValue)
        {
            var existente = await _svc.ObterPorIdAsync(id.Value);
            if (existente != null) Palavra = existente;
            Editando = true;
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            var cats = await _catSvc.ObterTodasAsync();
            Categorias = cats.Select(c => new SelectListItem(c.Nome, c.Id.ToString())).ToList();
            return Page();
        }

        try
        {
            if (Palavra.DataCriacao == default) Palavra.DataCriacao = DateTime.UtcNow;
            Palavra.AutorId = null;
            await _svc.SalvarAsync(Palavra);
            TempData["Mensagem"] = Palavra.Id == 0 ? "✅ Palavra criada!" : "✅ Palavra atualizada!";
            return RedirectToPage("Index");
        }
        catch (Exception ex)
        {
            Erro = $"❌ Erro: {ex.Message}";
            var cats = await _catSvc.ObterTodasAsync();
            Categorias = cats.Select(c => new SelectListItem(c.Nome, c.Id.ToString())).ToList();
            return Page();
        }
    }
}
