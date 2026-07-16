using System.ComponentModel.DataAnnotations;

namespace AnkietyWebowe.Models;

public class Ankieta
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Tytul { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Opis { get; set; }

    public DateTime DataUtworzenia { get; set; } = DateTime.UtcNow;

    [Required]
    public string TworzycielId { get; set; } = string.Empty;

    public Uzytkownik? Tworzyciel { get; set; }

    public ICollection<Opcja> Opcje { get; set; } = new List<Opcja>();
}
