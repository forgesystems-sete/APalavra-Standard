using APalavra.Application.Services;
using APalavra.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace APalavra.Web.Pages.Livro;

public class IndexModel : PageModel
{
    private readonly PalavraService _svc;

    public IndexModel(PalavraService svc) => _svc = svc;
    public List<APalavra.Domain.Entities.Palavra> Palavras { get; set; } = new();

    public async Task OnGetAsync()
    {
        Palavras = await _svc.ObterPublicadasAsync();
    }

    public async Task<IActionResult> OnGetExportarPdfAsync()
    {
        var bytes = await Task.FromResult(Array.Empty<byte>()); // exportar via QuestPDF futuramente
        return File(bytes, "application/pdf", "apalavra-livro.pdf");
    }
}
