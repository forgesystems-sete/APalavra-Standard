using Microsoft.AspNetCore.Mvc.RazorPages;

namespace APalavra.Web.Pages.Comunidade;

public class IndexModel : PageModel
{
    public List<MensagemViewModel> Mensagens { get; set; } = new();

    public void OnGet()
    {
        Mensagens = new List<MensagemViewModel>
        {
            new() { AutorNome = "Maria Silva", Conteudo = "Que benção! 🙏", DataFormatada = "há 2 horas" },
            new() { AutorNome = "João Costa", Conteudo = "Alguém tem sugestão de leitura?", DataFormatada = "há 5 horas" }
        };
    }
}

public class MensagemViewModel
{
    public string AutorNome { get; set; } = "";
    public string Conteudo { get; set; } = "";
    public string DataFormatada { get; set; } = "";
}
