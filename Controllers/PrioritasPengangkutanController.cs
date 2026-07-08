using Microsoft.AspNetCore.Mvc;
using MonitoringSampahSmartCity.Models;

namespace MonitoringSampahSmartCity.Controllers
{
    public class PrioritasPengangkutanController : Controller
    {
        private readonly IPrioritasPengangkutanService _service;

        public PrioritasPengangkutanController(IPrioritasPengangkutanService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _service.GetPrioritasAsync();

            return View(model);
        }

        public async Task<IActionResult> Detail(Guid id)
        {
            var model = await _service.GetByIdAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

    }
}