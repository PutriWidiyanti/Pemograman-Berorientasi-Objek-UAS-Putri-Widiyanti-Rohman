using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using MonitoringSampahSmartCity.Documents;

namespace MonitoringSampahSmartCity.Controllers
{
    public class LaporanPengangkutanController : Controller
    {
        private readonly ILaporanPengangkutanService _service;

        public LaporanPengangkutanController(ILaporanPengangkutanService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(
    DateTime? tanggalMulai,
    DateTime? tanggalSelesai)
        {
            var vm = new LaporanPengangkutanViewModel();

            vm.TanggalMulai = tanggalMulai;

            vm.TanggalSelesai = tanggalSelesai;

            vm.Data = await _service.GetLaporanAsync(
                tanggalMulai,
                tanggalSelesai);

            return View(vm);
        }

        public async Task<IActionResult> Print(
DateTime? tanggalMulai,
DateTime? tanggalSelesai)
        {
            var data = await _service.GetLaporanAsync(
                tanggalMulai,
                tanggalSelesai);

            return View(data);
        }

        public async Task<IActionResult> ExportPdf(
    DateTime? tanggalMulai,
    DateTime? tanggalSelesai)
        {
            var data = await _service.GetLaporanAsync(
                tanggalMulai,
                tanggalSelesai);

            var document = new LaporanPengangkutanDocument(data);

            var pdf = document.GeneratePdf();

            return File(
                pdf,
                "application/pdf",
                $"LaporanPengangkutan_{DateTime.Now:yyyyMMddHHmmss}.pdf");
        }

    }
}