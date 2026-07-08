using Microsoft.AspNetCore.Mvc;
using MonitoringSampahSmartCity.Models;
using MonitoringSampahSmartCity.Services.Implementations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MonitoringSampahSmartCity.Controllers
{
    public class RiwayatPengangkutanController : Controller
    {

        private readonly IRiwayatPengangkutanService _service;
        private readonly IPetugasService _petugasService;
        private readonly ITempatSampahService _tempatSampahService;

        public RiwayatPengangkutanController(IRiwayatPengangkutanService riwayatPengangkutanService, IPetugasService petugasService, ITempatSampahService tempatSampahService)
        {
            _service = riwayatPengangkutanService;
            _petugasService = petugasService;
            _tempatSampahService = tempatSampahService;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _service.GetAllAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var petugas = await _petugasService.GetAllAsync();
            var tempatSampah = await _tempatSampahService.GetAllAsync();

            ViewBag.Petugas = new SelectList(
                petugas,
                "PetugasId",   // Value
                "NamaPetugas");       // Text yang ditampilkan

            ViewBag.TempatSampah = await _tempatSampahService.GetAllAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RiwayatPengangkutan model)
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

                ViewBag.Petugas = new SelectList(
            await _petugasService.GetAllAsync(),
            "PetugasId",
            "NamaPetugas",
            model.PetugasId);

                ViewBag.TempatSampah = await _tempatSampahService.GetAllAsync();

                return View(model);
            }

            await _service.CreateAsync(model);

            TempData["Success"] = "Data berhasil disimpan.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var data = await _service.GetByIdAsync(id);

            if (data == null)
                return NotFound();

            ViewBag.Petugas = await _petugasService.GetAllAsync();
            ViewBag.TempatSampah = await _tempatSampahService.GetAllAsync();

            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RiwayatPengangkutan model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Petugas = await _petugasService.GetAllAsync();
                ViewBag.TempatSampah = await _tempatSampahService.GetAllAsync();

                return View(model);
            }

            await _service.UpdateAsync(model);

            TempData["Success"] = "Data berhasil diperbarui.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);

            TempData["Success"] = "Data berhasil dihapus.";

            return RedirectToAction(nameof(Index));
        }
    }
}