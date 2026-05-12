using System.ComponentModel.DataAnnotations;

namespace APalavra.Domain.Entities;

public class Categoria
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Nome { get; set; } = "";
    public string Slug { get; set; } = "";
    public virtual ICollection<Palavra> Palavras { get; set; } = new List<Palavra>();
}
