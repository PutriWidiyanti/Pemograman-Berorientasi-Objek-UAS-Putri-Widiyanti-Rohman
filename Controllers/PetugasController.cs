using Microsoft.AspNetCore.Mvc;
using MonitoringSampahSmartCity.Models;

namespace MonitoringSampahSmartCity.Controllers
{
    public class PetugasController : Controller
    {
        private readonly IPetugasService _service;

        public PetugasController(IPetugasService service)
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
        public async Task<IActionResult> Create(Petugas model)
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
            if (await _service.IsExistAsync(model.NamaPetugas, model.AreaKerja))
            {
                ModelState.AddModelError("", "Data petugas tersebut sudah terdaftar.");
                return View(model);
            }

            // 3. Simpan ke database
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

            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Petugas model)
        {
            if (!ModelState.IsValid)
            {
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