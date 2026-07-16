using AnkietyWebowe.Data;
using AnkietyWebowe.Models;
using AnkietyWebowe.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnkietyWebowe.Controllers;

[Authorize]
public class AnkietyController : Controller
{
    private readonly BazaDanych              _baza;
    private readonly UserManager<Uzytkownik> _menedzerUzytkownikow;

    public AnkietyController(BazaDanych baza, UserManager<Uzytkownik> menedzerUzytkownikow)
    {
        _baza                 = baza;
        _menedzerUzytkownikow = menedzerUzytkownikow;
    }

    public async Task<IActionResult> Lista()
    {
        var ankiety = await _baza.Ankiety
            .Include(a => a.Opcje)
                .ThenInclude(o => o.Glosy)
            .Include(a => a.Tworzyciel)
            .OrderByDescending(a => a.DataUtworzenia)
            .ToListAsync();

        var idUzytkownika = _menedzerUzytkownikow.GetUserId(User)!;

        var zaglosowaneId = await _baza.Glosy
            .Where(g => g.UzytkownikId == idUzytkownika)
            .Select(g => g.AnkietaId)
            .ToListAsync();

        ViewBag.IdUzytkownika = idUzytkownika;
        ViewBag.ZaglosowaneId = zaglosowaneId;

        return View(ankiety);
    }

    [Authorize(Roles = "Ankieter")]
    public IActionResult Utworz()
    {
        return View(new ModelTworzenia());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Ankieter")]
    public async Task<IActionResult> Utworz(ModelTworzenia model)
    {
        model.Opcje = model.Opcje
            .Where(o => !string.IsNullOrWhiteSpace(o))
            .Distinct()
            .ToList();

        if (model.Opcje.Count < 2)
            ModelState.AddModelError("Opcje", "Ankieta musi zawierać co najmniej 2 niepuste opcje.");

        if (!ModelState.IsValid)
            return View(model);

        var ankieta = new Ankieta
        {
            Tytul          = model.Tytul.Trim(),
            Opis           = model.Opis?.Trim(),
            DataUtworzenia = DateTime.UtcNow,
            TworzycielId   = _menedzerUzytkownikow.GetUserId(User)!,
            Opcje          = model.Opcje.Select(o => new Opcja { Tresc = o.Trim() }).ToList()
        };

        _baza.Ankiety.Add(ankieta);
        await _baza.SaveChangesAsync();

        TempData["Sukces"] = "Ankieta została pomyślnie utworzona!";
        return RedirectToAction(nameof(Lista));
    }

    [Authorize(Roles = "Respondent")]
    public async Task<IActionResult> Glosuj(int id)
    {
        var ankieta = await _baza.Ankiety
            .Include(a => a.Opcje)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (ankieta is null) return NotFound();

        var idUzytkownika = _menedzerUzytkownikow.GetUserId(User)!;
        bool juzGlosowal  = await _baza.Glosy
            .AnyAsync(g => g.AnkietaId == id && g.UzytkownikId == idUzytkownika);

        if (juzGlosowal)
        {
            TempData["Info"] = "Już oddałeś/aś głos w tej ankiecie. Poniżej wyniki.";
            return RedirectToAction(nameof(Wyniki), new { id });
        }

        var model = new ModelGlosowania
        {
            AnkietaId    = ankieta.Id,
            TytulAnkiety = ankieta.Tytul,
            OpisAnkiety  = ankieta.Opis,
            Opcje        = ankieta.Opcje
                .Select(o => new OpcjaGlosowania { Id = o.Id, Tresc = o.Tresc })
                .ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Respondent")]
    public async Task<IActionResult> Glosuj(ModelGlosowania model)
    {
        var idUzytkownika = _menedzerUzytkownikow.GetUserId(User)!;

        bool juzGlosowal = await _baza.Glosy
            .AnyAsync(g => g.AnkietaId == model.AnkietaId && g.UzytkownikId == idUzytkownika);

        if (juzGlosowal)
        {
            TempData["Ostrzezenie"] = "Twój głos był już zarejestrowany.";
            return RedirectToAction(nameof(Wyniki), new { id = model.AnkietaId });
        }

        if (!ModelState.IsValid)
        {
            var ankieta = await _baza.Ankiety
                .Include(a => a.Opcje)
                .FirstOrDefaultAsync(a => a.Id == model.AnkietaId);

            if (ankieta is null) return NotFound();

            model.TytulAnkiety = ankieta.Tytul;
            model.OpisAnkiety  = ankieta.Opis;
            model.Opcje = ankieta.Opcje
                .Select(o => new OpcjaGlosowania { Id = o.Id, Tresc = o.Tresc })
                .ToList();

            return View(model);
        }

        var opcja = await _baza.Opcje
            .FirstOrDefaultAsync(o => o.Id == model.WybranaOpcjaId && o.AnkietaId == model.AnkietaId);

        if (opcja is null) return BadRequest("Nieprawidłowa opcja.");

        var glos = new Glos
        {
            OpcjaId        = opcja.Id,
            AnkietaId      = model.AnkietaId,
            UzytkownikId   = idUzytkownika,
            DataGlosowania = DateTime.UtcNow
        };

        _baza.Glosy.Add(glos);
        await _baza.SaveChangesAsync();

        TempData["Sukces"] = "Twój głos został zapisany! Oto aktualne wyniki.";
        return RedirectToAction(nameof(Wyniki), new { id = model.AnkietaId });
    }

    public async Task<IActionResult> Wyniki(int id)
    {
        var ankieta = await _baza.Ankiety
            .Include(a => a.Opcje)
                .ThenInclude(o => o.Glosy)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (ankieta is null) return NotFound();

        int lacznie = ankieta.Opcje.Sum(o => o.Glosy.Count);

        var model = new ModelWynikow
        {
            AnkietaId    = ankieta.Id,
            TytulAnkiety = ankieta.Tytul,
            OpisAnkiety  = ankieta.Opis,
            LiczbaGlosow = lacznie,
            Wyniki       = ankieta.Opcje
                .Select(o => new OpcjaWyniku
                {
                    Tresc        = o.Tresc,
                    LiczbaGlosow = o.Glosy.Count,
                    Procent      = lacznie > 0
                        ? Math.Round((double)o.Glosy.Count / lacznie * 100, 1)
                        : 0
                })
                .OrderByDescending(w => w.LiczbaGlosow)
                .ToList()
        };

        return View(model);
    }

    [Authorize(Roles = "Ankieter")]
    public async Task<IActionResult> Glosy(int id)
    {
        var ankieta = await _baza.Ankiety
            .FirstOrDefaultAsync(a => a.Id == id);

        if (ankieta is null) return NotFound();

        var glosy = await _baza.Glosy
            .Where(g => g.AnkietaId == id)
            .Include(g => g.Opcja)
            .OrderByDescending(g => g.DataGlosowania)
            .ToListAsync();

        var idyGlosujacych = glosy.Select(g => g.UzytkownikId).Distinct().ToList();
        var glosujacy = await _baza.Users
            .Where(u => idyGlosujacych.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id);

        var model = new ModelPelnejListyGlosow
        {
            AnkietaId    = ankieta.Id,
            TytulAnkiety = ankieta.Tytul,
            Glosy        = glosy.Select(g => new WierszGlosu
            {
                ImieNazwisko = glosujacy.TryGetValue(g.UzytkownikId, out var uzytkownik)
                    ? uzytkownik.ImieNazwisko
                    : "(usunięte konto)",
                Email = glosujacy.TryGetValue(g.UzytkownikId, out var uzytkownik2)
                    ? uzytkownik2.Email ?? string.Empty
                    : string.Empty,
                WybranaOpcja   = g.Opcja.Tresc,
                DataGlosowania = g.DataGlosowania
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Ankieter")]
    public async Task<IActionResult> Usun(int id)
    {
        var idUzytkownika = _menedzerUzytkownikow.GetUserId(User)!;

        var ankieta = await _baza.Ankiety
            .FirstOrDefaultAsync(a => a.Id == id && a.TworzycielId == idUzytkownika);

        if (ankieta is null) return Forbid();

        _baza.Ankiety.Remove(ankieta);
        await _baza.SaveChangesAsync();

        TempData["Sukces"] = "Ankieta została usunięta.";
        return RedirectToAction(nameof(Lista));
    }
}
