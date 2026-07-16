using System.ComponentModel.DataAnnotations;

namespace AnkietyWebowe.ViewModels;

public class ModelLogowania
{
    [Required(ErrorMessage = "Email jest wymagany")]
    [EmailAddress(ErrorMessage = "Nieprawidłowy format email")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hasło jest wymagane")]
    [DataType(DataType.Password)]
    [Display(Name = "Hasło")]
    public string Haslo { get; set; } = string.Empty;

    [Display(Name = "Zapamiętaj mnie")]
    public bool Zapamietaj { get; set; }
}

public class ModelRejestracji
{
    [Required(ErrorMessage = "Imię i nazwisko jest wymagane")]
    [MaxLength(100)]
    [Display(Name = "Imię i nazwisko")]
    public string ImieNazwisko { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email jest wymagany")]
    [EmailAddress(ErrorMessage = "Nieprawidłowy format email")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hasło jest wymagane")]
    [StringLength(100, ErrorMessage = "Hasło musi mieć co najmniej {2} znaków.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Display(Name = "Hasło")]
    public string Haslo { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Potwierdź hasło")]
    [Compare("Haslo", ErrorMessage = "Hasła się nie zgadzają.")]
    public string PotwierdzHaslo { get; set; } = string.Empty;
}

public class ModelTworzenia
{
    [Required(ErrorMessage = "Tytuł jest wymagany")]
    [MaxLength(200, ErrorMessage = "Tytuł nie może przekraczać 200 znaków")]
    [Display(Name = "Tytuł ankiety")]
    public string Tytul { get; set; } = string.Empty;

    [MaxLength(1000)]
    [Display(Name = "Opis (opcjonalny)")]
    public string? Opis { get; set; }

    [Display(Name = "Opcje odpowiedzi")]
    public List<string> Opcje { get; set; } = new() { "", "" };
}

public class ModelGlosowania
{
    public int     AnkietaId    { get; set; }
    public string  TytulAnkiety { get; set; } = string.Empty;
    public string? OpisAnkiety  { get; set; }

    public List<OpcjaGlosowania> Opcje { get; set; } = new();

    [Required(ErrorMessage = "Wybierz jedną opcję")]
    public int? WybranaOpcjaId { get; set; }
}

public class OpcjaGlosowania
{
    public int    Id    { get; set; }
    public string Tresc { get; set; } = string.Empty;
}

public class ModelWynikow
{
    public int     AnkietaId     { get; set; }
    public string  TytulAnkiety  { get; set; } = string.Empty;
    public string? OpisAnkiety   { get; set; }
    public int     LiczbaGlosow  { get; set; }

    public List<OpcjaWyniku> Wyniki { get; set; } = new();
}

public class OpcjaWyniku
{
    public string Tresc        { get; set; } = string.Empty;
    public int    LiczbaGlosow { get; set; }
    public double Procent      { get; set; }
}

public class ModelPelnejListyGlosow
{
    public int    AnkietaId    { get; set; }
    public string TytulAnkiety { get; set; } = string.Empty;

    public List<WierszGlosu> Glosy { get; set; } = new();
}

public class WierszGlosu
{
    public string   ImieNazwisko   { get; set; } = string.Empty;
    public string   Email          { get; set; } = string.Empty;
    public string   WybranaOpcja   { get; set; } = string.Empty;
    public DateTime DataGlosowania { get; set; }
}
