using System.ComponentModel.DataAnnotations;

namespace AnkietyWebowe.Models;

public class Opcja
{
    public int Id { get; set; }

    [Required]
    [MaxLength(300)]
    public string Tresc { get; set; } = string.Empty;

    public int AnkietaId { get; set; }

    public Ankieta Ankieta { get; set; } = null!;

    public ICollection<Glos> Glosy { get; set; } = new List<Glos>();
}
