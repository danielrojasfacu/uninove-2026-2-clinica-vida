using ClinicaVida.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace ClinicaVida.Web.Controllers;

public class ContaController(SignInManager<IdentityUser> signIn, UserManager<IdentityUser> users) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null) { ViewData["ReturnUrl"] = returnUrl; return View(); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel modelo, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(modelo);
        var resultado = await signIn.PasswordSignInAsync(modelo.Email, modelo.Senha, modelo.Lembrar, lockoutOnFailure: true);
        if (resultado.Succeeded) return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl!) : RedirectToAction("Index", "Home");
        ModelState.AddModelError("", "E-mail ou senha inválidos.");
        return View(modelo);
    }
    [HttpGet]
    [ActionName("Registrar")]
    public IActionResult Register() => View();
    [HttpPost, ValidateAntiForgeryToken]
    [ActionName("Registrar")]
    public async Task<IActionResult> Register(RegistroViewModel modelo)
    {
        if (!ModelState.IsValid) return View(modelo);
        var usuario = new IdentityUser { UserName = modelo.Email, Email = modelo.Email };
        var resultado = await users.CreateAsync(usuario, modelo.Senha);
        if (resultado.Succeeded) { await signIn.SignInAsync(usuario, false); return RedirectToAction("Index", "Home"); }
        foreach (var erro in resultado.Errors) ModelState.AddModelError("", erro.Description);
        return View(modelo);
    }
    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout() { await signIn.SignOutAsync(); return RedirectToAction("Index", "Home"); }
    [HttpGet]
    [ActionName("AcessoNegado")]
    public IActionResult AccessDenied() => View();
}
