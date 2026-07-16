using Microsoft.AspNetCore.Identity;

namespace AnkietyWebowe.Models;

public class Uzytkownik : IdentityUser
{
    public string ImieNazwisko { get; set; } = string.Empty;
}
