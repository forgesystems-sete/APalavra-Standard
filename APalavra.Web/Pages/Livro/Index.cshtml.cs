using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using APalavra.Application.Services;
using PalavraEntidade = APalavra.Domain.Entities.Palavra;

namespace APalavra.Web.Pages.Livro;

public class IndexModel : PageModel
{
    private readonly PalavraService _svc;
    public List<PalavraEntidade> Palavras { get; set; } = new();
    public IndexModel(PalavraService svc) => _svc = svc;

    public async Task OnGetAsync()
    {
        Palavras = await _svc.ObterPublicadasAsync();
    }

    public async Task<IActionResult> OnGetExportarPdfAsync()
    {
        var bytes = await Task.FromResult(Array.Empty<byte>());
        return File(bytes, "application/pdf", "apalavra-livro.pdf");
    }
}
