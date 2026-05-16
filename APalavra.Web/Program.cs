using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using APalavra.Application.Services;
using APalavra.Domain.Interfaces;
using APalavra.Infrastructure.Data;
using APalavra.Infrastructure.Repositories;
using APalavra.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Banco de dados (MariaDB / SQLite) ────────────────────
var provider = builder.Configuration["DatabaseProvider"] ?? "SQLite";
var connStr = builder.Configuration.GetConnectionString("Default") ?? "Data Source=apalavra-standard.db";

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (provider.Equals("MariaDB", StringComparison.OrdinalIgnoreCase))
    {
        var version = ServerVersion.AutoDetect(connStr);
        options.UseMySql(connStr, version);
    }
    else
        options.UseSqlite(connStr);
});

// ── Autenticação por cookie ──────────────────────────────
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Login";
        options.LogoutPath = "/Admin/Logout";
        options.AccessDeniedPath = "/Admin/Login";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(4);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

// ── Razor Pages ───────────────────────────────────────────
builder.Services.AddRazorPages();

// ── Injeção de dependência ───────────────────────────────
builder.Services.AddScoped<IPalavraRepository, PalavraRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IComentarioRepository, ComentarioRepository>();
builder.Services.AddScoped<ICurtidaRepository, CurtidaRepository>();
builder.Services.AddScoped<IInscritoNewsletterRepository, InscritoNewsletterRepository>();

builder.Services.AddScoped<PalavraService>();
builder.Services.AddScoped<CategoriaService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<NewsletterService>();
builder.Services.AddScoped<CurtidaService>();
builder.Services.AddScoped<ComentarioService>();

builder.Services.AddScoped<IHtmlSanitizer, HtmlSanitizer>();
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<IEncryptionService, AesEncryptionService>();

var app = builder.Build();

// ── Middleware de exceção ─────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// ── Headers de segurança ──────────────────────────────────
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers["X-Frame-Options"] = "SAMEORIGIN";
    headers["X-Content-Type-Options"] = "nosniff";
    headers["Referrer-Policy"] = "no-referrer";
    headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    await next();
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// ── Mapeamento de Razor Pages ────────────────────────────
app.MapRazorPages();

// ── Porta dinâmica ───────────────────────────────────────
var port = Environment.GetEnvironmentVariable("PORT") ?? "10002";
app.Urls.Add($"http://0.0.0.0:{port}");

// ── Seed inicial ──────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!await db.Usuarios.AnyAsync())
    {
        db.Usuarios.Add(new APalavra.Domain.Entities.Usuario
        {
            Nome = "Admin",
            Email = "admin@apalavra.com",
            SenhaHash = BCrypt.Net.BCrypt.HashPassword("Admin@123!"),
            Papel = APalavra.Domain.Entities.PapelUsuario.Admin,
            Ativo = true
        });
        await db.SaveChangesAsync();
    }

    if (!await db.Categorias.AnyAsync())
    {
        db.Categorias.AddRange(
            new APalavra.Domain.Entities.Categoria { Nome = "Reflexão",   Slug = "reflexao" },
            new APalavra.Domain.Entities.Categoria { Nome = "Esperança",  Slug = "esperanca" },
            new APalavra.Domain.Entities.Categoria { Nome = "Fé",         Slug = "fe" },
            new APalavra.Domain.Entities.Categoria { Nome = "Amor",       Slug = "amor" },
            new APalavra.Domain.Entities.Categoria { Nome = "Graça",      Slug = "graca" },
            new APalavra.Domain.Entities.Categoria { Nome = "Oração",     Slug = "oracao" },
            new APalavra.Domain.Entities.Categoria { Nome = "Sabedoria",  Slug = "sabedoria" }
        );
        await db.SaveChangesAsync();
    }
}

app.Run();
