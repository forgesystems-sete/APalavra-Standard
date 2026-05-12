using Microsoft.EntityFrameworkCore;
using APalavra.Domain.Entities;

namespace APalavra.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Palavra> Palavras => Set<Palavra>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Comentario> Comentarios => Set<Comentario>();
    public DbSet<Curtida> Curtidas => Set<Curtida>();
    public DbSet<InscritoNewsletter> InscritosNewsletter => Set<InscritoNewsletter>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Categoria>(c =>
        {
            c.HasIndex(x => x.Nome).IsUnique();
            c.Property(x => x.Nome).IsRequired().HasMaxLength(100);
        });

        builder.Entity<Palavra>(p =>
        {
            p.HasIndex(x => x.DataCriacao);
            p.HasIndex(x => x.CategoriaId);
            p.Property(x => x.Titulo).IsRequired().HasMaxLength(200);
            p.Property(x => x.Conteudo).IsRequired().HasMaxLength(5000);
            p.HasOne(x => x.Categoria).WithMany(c => c.Palavras).HasForeignKey(x => x.CategoriaId).OnDelete(DeleteBehavior.Restrict);
            p.HasOne(x => x.Autor).WithMany(u => u.Palavras).HasForeignKey(x => x.AutorId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<Usuario>(u =>
        {
            u.HasIndex(x => x.Email).IsUnique();
            u.Property(x => x.Nome).IsRequired().HasMaxLength(100);
            u.Property(x => x.Email).IsRequired().HasMaxLength(150);
            u.Property(x => x.SenhaHash).IsRequired();
        });

        builder.Entity<Comentario>(c =>
        {
            c.HasIndex(x => x.PalavraId);
            c.HasIndex(x => x.Status);
            c.Property(x => x.AutorNome).IsRequired().HasMaxLength(100);
            c.Property(x => x.Conteudo).IsRequired().HasMaxLength(1000);
            c.HasOne(x => x.Palavra).WithMany(p => p.Comentarios).HasForeignKey(x => x.PalavraId).OnDelete(DeleteBehavior.Cascade);
            c.HasOne(x => x.Parent).WithMany(x => x.Respostas).HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Curtida>(c =>
        {
            c.HasIndex(x => new { x.IP, x.PalavraId }).IsUnique();
            c.HasIndex(x => new { x.IP, x.ComentarioId }).IsUnique();
            c.HasOne(x => x.Palavra).WithMany(p => p.Curtidas).HasForeignKey(x => x.PalavraId).OnDelete(DeleteBehavior.Cascade);
            c.HasOne(x => x.Comentario).WithMany(c => c.Curtidas).HasForeignKey(x => x.ComentarioId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<InscritoNewsletter>(i =>
        {
            i.HasIndex(x => x.Email).IsUnique();
            i.HasIndex(x => x.TokenConfirmacao).IsUnique();
            i.Property(x => x.Email).IsRequired().HasMaxLength(150);
        });
    }
}
