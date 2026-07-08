using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitoringSampahSmartCity.Models;
using MonitoringSampahSmartCity.Services.Implementations;

namespace MonitoringSampahSmartCity.Controllers;

public class AccountController : Controller
{
    private readonly IUserService _service;

    public AccountController(IUserService service)
    {
        _service = service;
    }

    [AllowAnonymous]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _service.LoginAsync(
            model.Email,
            model.Password);

        if (user == null)
        {
            ModelState.AddModelError("", "Email atau Password salah.");
            return View(model);
        }

        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name,user.Nama),

        new Claim(ClaimTypes.NameIdentifier,user.UserId.ToString()),

        new Claim(ClaimTypes.Role,user.Role)
    };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return RedirectToAction("Index", "Dashboard");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Login");
    }

    [AllowAnonymous]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Register(User model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _service.CreateAsync(model);

        TempData["Success"] = "Registrasi berhasil. Silakan login.";

        return RedirectToAction("Login");
    }
}
