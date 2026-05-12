using System.ComponentModel.DataAnnotations;

namespace APalavra.Domain.Entities;

public class Palavra
{
    public int Id { get; set; }
    [Required, MaxLength(200)] public string Titulo { get; set; } = "";
    [Required, MaxLength(5000)] public string Conteudo { get; set; } = "";
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public bool Publicado { get; set; } = true;

    public int CategoriaId { get; set; }
    public virtual Categoria? Categoria { get; set; }

    public int? AutorId { get; set; }
    public virtual Usuario? Autor { get; set; }

    public virtual ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
    public virtual ICollection<Curtida> Curtidas { get; set; } = new List<Curtida>();
}
