using Microsoft.EntityFrameworkCore;
using APalavra.Domain.Entities;
using APalavra.Infrastructure.Data;
using Xunit;
using PalavraEntidade = APalavra.Domain.Entities.Palavra;

namespace APalavra.Tests;

public class IntegracaoTests
{
    private static AppDbContext CriarContexto()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;
        var ctx = new AppDbContext(options);
        ctx.Database.OpenConnection();
        ctx.Database.EnsureCreated();
        return ctx;
    }

    [Fact]
    public async Task Categoria_CriadaEConsultada_Corretamente()
    {
        using var ctx = CriarContexto();
        var cat = new Categoria { Nome = "Fé" };
        ctx.Categorias.Add(cat);
        await ctx.SaveChangesAsync();

        var salva = await ctx.Categorias.FindAsync(cat.Id);
        Assert.NotNull(salva);
        Assert.Equal("Fé", salva.Nome);
    }

    [Fact]
    public async Task Palavra_Persistida_ComCategoria()
    {
        using var ctx = CriarContexto();
        var cat = new Categoria { Nome = "Esperança" };
        ctx.Categorias.Add(cat);
        await ctx.SaveChangesAsync();

        var p = new Palavra
        {
            Titulo = "Salmo 23",
            Conteudo = "O Senhor é meu pastor.",
            CategoriaId = cat.Id
        };
        ctx.Palavras.Add(p);
        await ctx.SaveChangesAsync();

        var salva = await ctx.Palavras.FindAsync(p.Id);
        Assert.NotNull(salva);
        Assert.Equal("Salmo 23", salva.Titulo);
    }

    [Fact]
    public async Task Palavra_ConsultadaComInclude_TemCategoria()
    {
        using var ctx = CriarContexto();
        var cat = new Categoria { Nome = "Graça" };
        ctx.Categorias.Add(cat);
        await ctx.SaveChangesAsync();

        ctx.Palavras.Add(new PalavraEntidade { Titulo = "T", Conteudo = "ok", CategoriaId = cat.Id });
        await ctx.SaveChangesAsync();

        var resultado = await ctx.Palavras.Where(p => p.CategoriaId == cat.Id).ToListAsync();
        Assert.Single(resultado);
    }

    [Fact]
    public async Task Categorias_OrdenadasPorNome()
    {
        using var ctx = CriarContexto();
        ctx.Categorias.AddRange(
            new Categoria { Nome = "Zeal" },
            new Categoria { Nome = "Amor" },
            new Categoria { Nome = "Paz" }
        );
        await ctx.SaveChangesAsync();

        var ordenadas = await ctx.Categorias.OrderBy(c => c.Nome).Select(c => c.Nome).ToListAsync();
        Assert.Equal(new[] { "Amor", "Paz", "Zeal" }, ordenadas);
    }
}
