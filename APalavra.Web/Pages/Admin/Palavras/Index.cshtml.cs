using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using APalavra.Application.Services;
using PalavraEntidade = APalavra.Domain.Entities.Palavra;

namespace APalavra.Web.Pages.Admin.Palavras;

[Authorize(Roles = "Admin,Editor")]
public class IndexModel : PageModel
{
    private readonly PalavraService _svc;
    public List<PalavraEntidade> Palavras { get; set; } = new();
    [TempData] public string? Mensagem { get; set; }

    public IndexModel(PalavraService svc) => _svc = svc;

    public async Task OnGetAsync() => Palavras = await _svc.ObterPublicadasAsync();

    public async Task<IActionResult> OnPostExcluirAsync(int id)
    {
        await _svc.RemoverAsync(id);
        Mensagem = "🗑️ Palavra removida.";
        return RedirectToPage();
    }
}
