using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using APalavra.Application.Services;

namespace APalavra.Web.Pages;

public class CadastroModel : PageModel
{
    private readonly AuthService _auth;
    public string? Erro { get; set; }
    public string? Sucesso { get; set; }

    public CadastroModel(AuthService auth) => _auth = auth;

    public async Task<IActionResult> OnPostAsync(string nome, string email, string senha)
    {
        try
        {
            await _auth.RegistrarAsync(nome, email, senha, "Autor");
            Sucesso = "Conta criada com sucesso! Faça login para continuar.";
        }
        catch (InvalidOperationException ex) { Erro = ex.Message; }
        return Page();
    }
}
