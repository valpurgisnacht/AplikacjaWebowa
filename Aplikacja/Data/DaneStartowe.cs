using AnkietyWebowe.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AnkietyWebowe.Data;

public static class DaneStartowe
{
    public const string RolaAnkieter  = "Ankieter";
    public const string RolaRespondent = "Respondent";

    public static async Task InicjalizujAsync(IServiceProvider serwisy)
    {
        var baza          = serwisy.GetRequiredService<BazaDanych>();
        var menedzerRol   = serwisy.GetRequiredService<RoleManager<IdentityRole>>();
        var menedzerUzytk = serwisy.GetRequiredService<UserManager<Uzytkownik>>();

        await baza.Database.EnsureCreatedAsync();

        foreach (var rola in new[] { RolaAnkieter, RolaRespondent })
        {
            if (!await menedzerRol.RoleExistsAsync(rola))
                await menedzerRol.CreateAsync(new IdentityRole(rola));
        }

        if (await menedzerUzytk.FindByEmailAsync("ankieter@demo.pl") is null)
        {
            var uzytkownik = new Uzytkownik
            {
                UserName       = "ankieter@demo.pl",
                Email          = "ankieter@demo.pl",
                ImieNazwisko   = "Jan Kowalski",
                EmailConfirmed = true
            };
            var wynik = await menedzerUzytk.CreateAsync(uzytkownik, "Haslo123");
            if (wynik.Succeeded)
                await menedzerUzytk.AddToRoleAsync(uzytkownik, RolaAnkieter);
        }

        if (await menedzerUzytk.FindByEmailAsync("respondent@demo.pl") is null)
        {
            var uzytkownik = new Uzytkownik
            {
                UserName       = "respondent@demo.pl",
                Email          = "respondent@demo.pl",
                ImieNazwisko   = "Anna Nowak",
                EmailConfirmed = true
            };
            var wynik = await menedzerUzytk.CreateAsync(uzytkownik, "Haslo123");
            if (wynik.Succeeded)
                await menedzerUzytk.AddToRoleAsync(uzytkownik, RolaRespondent);
        }

        if (!await baza.Ankiety.AnyAsync())
        {
            var ankieter = await menedzerUzytk.FindByEmailAsync("ankieter@demo.pl");
            if (ankieter is not null)
            {
                var ankieta = new Ankieta
                {
                    Tytul           = "Ulubiony język programowania",
                    Opis            = "Która technologia jest Twoją ulubioną?",
                    DataUtworzenia  = DateTime.UtcNow,
                    TworzycielId    = ankieter.Id,
                    Opcje           = new List<Opcja>
                    {
                        new() { Tresc = "C# / .NET" },
                        new() { Tresc = "Python"    },
                        new() { Tresc = "JavaScript"},
                        new() { Tresc = "Java"      }
                    }
                };
                baza.Ankiety.Add(ankieta);
                await baza.SaveChangesAsync();
            }
        }
    }
}
