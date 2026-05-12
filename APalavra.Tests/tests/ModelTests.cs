using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using APalavra.Domain.Entities;
using APalavra.Infrastructure.Data;
using Xunit;
using PalavraEntidade = APalavra.Domain.Entities.Palavra;

namespace APalavra.Tests;

public class ModelTests
{
    private static List<ValidationResult> Validar(object obj)
    {
        var ctx = new ValidationContext(obj);
        var erros = new List<ValidationResult>();
        Validator.TryValidateObject(obj, ctx, erros, validateAllProperties: true);
        return erros;
    }

    [Fact]
    public void Palavra_Valida_SemErros()
    {
        var p = new PalavraEntidade { Titulo = "Salmo 23", Conteudo = "O Senhor é meu pastor.", CategoriaId = 1 };
        Assert.Empty(Validar(p));
    }

    [Fact]
    public void Palavra_TituloVazio_ErroObrigatorio()
    {
        var p = new PalavraEntidade { Titulo = "", Conteudo = "Texto.", CategoriaId = 1 };
        var erros = Validar(p);
        Assert.Contains(erros, e => e.MemberNames.Contains("Titulo"));
    }

    [Fact]
    public void Palavra_ConteudoVazio_ErroObrigatorio()
    {
        var p = new PalavraEntidade { Titulo = "T", Conteudo = "", CategoriaId = 1 };
        var erros = Validar(p);
        Assert.Contains(erros, e => e.MemberNames.Contains("Conteudo"));
    }

    [Fact]
    public void Palavra_TituloAcimaDe200Chars_ErroMaxLength()
    {
        var p = new PalavraEntidade { Titulo = new string('x', 201), Conteudo = "ok", CategoriaId = 1 };
        var erros = Validar(p);
        Assert.Contains(erros, e => e.MemberNames.Contains("Titulo"));
    }

    [Fact]
    public void Palavra_ConteudoAcimaDe5000Chars_ErroMaxLength()
    {
        var p = new PalavraEntidade { Titulo = "T", Conteudo = new string('x', 5001), CategoriaId = 1 };
        var erros = Validar(p);
        Assert.Contains(erros, e => e.MemberNames.Contains("Conteudo"));
    }

    [Fact]
    public void Palavra_ConteudoExatamente5000Chars_Valida()
    {
        var p = new PalavraEntidade { Titulo = "T", Conteudo = new string('x', 5000), CategoriaId = 1 };
        Assert.Empty(Validar(p));
    }

    [Fact]
    public void Categoria_NomeVazio_ErroObrigatorio()
    {
        var c = new Categoria { Nome = "" };
        var erros = Validar(c);
        Assert.Contains(erros, e => e.MemberNames.Contains("Nome"));
    }

    [Fact]
    public void Categoria_Valida_SemErros()
    {
        var c = new Categoria { Nome = "Reflexão" };
        Assert.Empty(Validar(c));
    }
}
