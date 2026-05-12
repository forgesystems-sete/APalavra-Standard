using System.ComponentModel.DataAnnotations;

namespace APalavra.Domain.Entities;

public class InscritoNewsletter
{
    public int Id { get; set; }

    [Required, MaxLength(150), EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string TokenConfirmacao { get; set; } = Guid.NewGuid().ToString("N");

    public bool Confirmado { get; set; } = false;

    public bool Ativo { get; set; } = true;

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
