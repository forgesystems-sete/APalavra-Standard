using Xunit;
using APalavra.Domain.Entities;

namespace APalavra.Tests;

public class SegurancaTests
{
    [Theory]
    [InlineData("<script>alert('xss')</script>")]
    [InlineData("<img src=x onerror=alert(1)>")]
    [InlineData("javascript:void(0)")]
    public void Palavra_ConteudoComTagsPerigosas_AindaArmazenavel(string conteudo)
    {
        var p = new Palavra
        {
            Titulo = "Teste",
            Conteudo = conteudo,
            CategoriaId = 1
        };
        Assert.Equal(conteudo, p.Conteudo);
    }
}
