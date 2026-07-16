using AnkietyWebowe.Data;
using AnkietyWebowe.Models;
using AnkietyWebowe.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AnkietyWebowe.Controllers;

public class KontoController : Controller
{
    private readonly UserManager<Uzytkownik>   _menedzerUzytkownikow;
    private readonly SignInManager<Uzytkownik> _menedzerSesji;

    public KontoController(
        UserManager<Uzytkownik>   menedzerUzytkownikow,
        SignInManager<Uzytkownik> menedzerSesji)
    {
        _menedzerUzytkownikow = menedzerUzytkownikow;
        _menedzerSesji        = menedzerSesji;
    }

    [HttpGet]
    public IActionResult Logowanie(string? powrotnyUrl = null)
    {
        if (_menedzerSesji.IsSignedIn(User))
            return RedirectToAction("Lista", "Ankiety");

        ViewData["PowrotnyUrl"] = powrotnyUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logowanie(ModelLogowania model, string? powrotnyUrl = null)
    {
        ViewData["PowrotnyUrl"] = powrotnyUrl;

        if (!ModelState.IsValid)
            return View(model);

        var wynik = await _menedzerSesji.PasswordSignInAsync(
            model.Email, model.Haslo, model.Zapamietaj, lockoutOnFailure: false);

        if (wynik.Succeeded)
            return LocalRedirect(powrotnyUrl ?? Url.Action("Index", "Start")!);

        ModelState.AddModelError(string.Empty, "Nieprawidłowy adres e-mail lub hasło.");
        return View(model);
    }

    [HttpGet]
    public IActionResult Rejestracja()
    {
        if (_menedzerSesji.IsSignedIn(User))
            return RedirectToAction("Index", "Start");

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rejestracja(ModelRejestracji model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var uzytkownik = new Uzytkownik
        {
            UserName       = model.Email,
            Email          = model.Email,
            ImieNazwisko   = model.ImieNazwisko,
            EmailConfirmed = true
        };

        var wynik = await _menedzerUzytkownikow.CreateAsync(uzytkownik, model.Haslo);

        if (wynik.Succeeded)
        {
            await _menedzerUzytkownikow.AddToRoleAsync(uzytkownik, DaneStartowe.RolaRespondent);
            await _menedzerSesji.SignInAsync(uzytkownik, isPersistent: false);
            TempData["Sukces"] = $"Witaj, {uzytkownik.ImieNazwisko}! Twoje konto zostało utworzone.";
            return RedirectToAction("Lista", "Ankiety");
        }

        foreach (var blad in wynik.Errors)
            ModelState.AddModelError(string.Empty, blad.Description);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Wyloguj()
    {
        await _menedzerSesji.SignOutAsync();
        return RedirectToAction("Index", "Start");
    }
}
