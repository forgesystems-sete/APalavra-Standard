using System.ComponentModel.DataAnnotations;

namespace APalavra.Domain.Entities;

public class Comentario
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string AutorNome { get; set; } = "";
    [MaxLength(150), EmailAddress] public string? AutorEmail { get; set; }
    [Required, MaxLength(1000)] public string Conteudo { get; set; } = "";
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public StatusComentario Status { get; set; } = StatusComentario.Pendente;
    public string? IP { get; set; }

    public int PalavraId { get; set; }
    public virtual Palavra Palavra { get; set; } = null!;

    public int? ParentId { get; set; }
    public virtual Comentario? Parent { get; set; }
    public virtual ICollection<Comentario> Respostas { get; set; } = new List<Comentario>();
    public virtual ICollection<Curtida> Curtidas { get; set; } = new List<Curtida>();
}
