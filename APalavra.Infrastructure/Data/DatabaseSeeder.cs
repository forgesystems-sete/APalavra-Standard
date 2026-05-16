using Microsoft.EntityFrameworkCore;
using APalavra.Domain.Entities;

namespace APalavra.Infrastructure.Data;
public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext ctx)
    {
        if (!await ctx.Categorias.AnyAsync())
        {
            ctx.Categorias.AddRange(
                new Categoria { Nome = "Reflexão",   Slug = "reflexao" },
                new Categoria { Nome = "Esperança",  Slug = "esperanca" },
                new Categoria { Nome = "Fé",         Slug = "fe" },
                new Categoria { Nome = "Amor",       Slug = "amor" },
                new Categoria { Nome = "Graça",      Slug = "graca" },
                new Categoria { Nome = "Oração",     Slug = "oracao" },
                new Categoria { Nome = "Sabedoria",  Slug = "sabedoria" }
            );
            await ctx.SaveChangesAsync();
        }
        if (!await ctx.Usuarios.AnyAsync())
        {
            ctx.Usuarios.Add(new Usuario
            {
                Nome = "Admin",
                Email = "admin@apalavra.com",
                SenhaHash = BCrypt.Net.BCrypt.HashPassword("Admin@123!"),
                Papel = PapelUsuario.Admin,
                Ativo = true
            });
            await ctx.SaveChangesAsync();
        }
    }
}
