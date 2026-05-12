using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using APalavra.Application.Services;
using CategoriaEntidade = APalavra.Domain.Entities.Categoria;
using PalavraEntidade = APalavra.Domain.Entities.Palavra;

namespace APalavra.Web.Pages.Admin;

[Authorize(Roles = "Admin,Editor")]
public class PalavrasModel : PageModel
{
    private readonly PalavraService _svc;
    private readonly CategoriaService _catSvc;

    public PalavrasModel(PalavraService svc, CategoriaService catSvc)
    {
        _svc = svc;
        _catSvc = catSvc;
    }

    public List<PalavraEntidade> Palavras { get; set; } = new();
    [BindProperty] public PalavraEntidade Palavra { get; set; } = new();
    [BindProperty] public List<CategoriaEntidade> Categorias { get; set; } = new();
    public bool ExibirFormulario { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        Palavras = await _svc.ObterPublicadasAsync();
        return Page();
    }

    public async Task<IActionResult> OnGetNova()
    {
        ExibirFormulario = true;
        Categorias = await _catSvc.ObterTodasAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostNovaAsync()
    {
        if (!ModelState.IsValid)
        {
            Categorias = await _catSvc.ObterTodasAsync();
            ExibirFormulario = true;
            return Page();
        }
        await _svc.SalvarAsync(Palavra);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRemoverAsync(int id)
    {
        await _svc.RemoverAsync(id);
        return RedirectToPage();
    }
}
