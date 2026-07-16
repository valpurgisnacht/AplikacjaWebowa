namespace AnkietyWebowe.Models;

public class Glos
{
    public int Id { get; set; }

    public int OpcjaId { get; set; }
    public Opcja Opcja { get; set; } = null!;

    public int AnkietaId { get; set; }

    public string UzytkownikId { get; set; } = string.Empty;

    public DateTime DataGlosowania { get; set; } = DateTime.UtcNow;
}
