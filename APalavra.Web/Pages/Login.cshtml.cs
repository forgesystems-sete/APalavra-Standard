using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using APalavra.Application.Services;
using APalavra.Domain.Entities;

namespace APalavra.Web.Pages;

public class LoginModel : PageModel
{
    private readonly AuthService _auth;
    public string? Erro { get; set; }

    public LoginModel(AuthService auth) => _auth = auth;

    public async Task<IActionResult> OnPostAsync(string email, string senha)
    {
        var usuario = await _auth.ValidarLoginAsync(email, senha);
        if (usuario == null)
        {
            Erro = "E-mail ou senha inválidos.";
            return Page();
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Papel.ToString())
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return usuario.Papel == PapelUsuario.Admin ? RedirectToPage("/Admin/Index") : RedirectToPage("/Index");
    }
}
