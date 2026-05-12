using Microsoft.EntityFrameworkCore;
using APalavra.Infrastructure.Data;

namespace APalavra.Tests;

internal static class TestHelpers
{
    public static AppDbContext CriarContexto()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;
        var ctx = new AppDbContext(options);
        ctx.Database.OpenConnection();
        ctx.Database.EnsureCreated();
        return ctx;
    }
}
