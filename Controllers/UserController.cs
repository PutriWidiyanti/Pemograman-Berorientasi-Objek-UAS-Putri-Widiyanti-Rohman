using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitoringSampahSmartCity.Models;
using MonitoringSampahSmartCity.Services.Implementations;

namespace MonitoringSampahSmartCity.Controllers;

public class UserController : Controller
{
    private readonly IUserService _service;

    public UserController(IUserService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var data = await _service.GetAllAsync();
        return View(data);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(User model)
    {
        Console.WriteLine("POST Create terpanggil");
        // 1. Validasi Data Annotation
        if (!ModelState.IsValid)
        {
            Console.WriteLine("ModelState Tidak Valid");

            foreach (var item in ModelState)
            {
                foreach (var error in item.Value.Errors)
                {
                    Console.WriteLine($"{item.Key} : {error.ErrorMessage}");
                }
            }

            return View(model);
        }

        // 2. Validasi tambahan (cek nama sudah ada atau belum)
        if (await _service.IsExistAsync(model.Email))
        {
            ModelState.AddModelError("", "Data user dengan email tersebut sudah terdaftar.");
            return View(model);
        }

        // 3. Simpan ke database
        await _service.CreateAsync(model);

        TempData["Success"] = "Data berhasil disimpan.";

        return RedirectToAction(nameof(Index));
    }

}
