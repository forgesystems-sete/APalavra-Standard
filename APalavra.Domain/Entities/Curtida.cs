namespace APalavra.Domain.Entities;

public class Curtida
{
    public int Id { get; set; }
    public string IP { get; set; } = "";
    public string? UserAgent { get; set; }
    public DateTime Data { get; set; } = DateTime.UtcNow;

    public int? PalavraId { get; set; }
    public virtual Palavra? Palavra { get; set; }

    public int? ComentarioId { get; set; }
    public virtual Comentario? Comentario { get; set; }
}
