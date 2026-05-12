using System.ComponentModel.DataAnnotations;

namespace APalavra.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Nome { get; set; } = "";
    [Required, MaxLength(150), EmailAddress] public string Email { get; set; } = "";
    [Required] public string SenhaHash { get; set; } = "";
    public PapelUsuario Papel { get; set; } = PapelUsuario.Autor;
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public virtual ICollection<Palavra> Palavras { get; set; } = new List<Palavra>();
}
