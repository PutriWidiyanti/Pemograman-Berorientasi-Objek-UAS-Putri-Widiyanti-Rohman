using Microsoft.EntityFrameworkCore;
using MonitoringSampahSmartCity.Data;
using MonitoringSampahSmartCity.Models;

namespace MonitoringSampahSmartCity.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardViewModel> GetDashboardAsync()
        {
            var today = DateTime.Today;

            DashboardViewModel dashboard = new();

            dashboard.TotalTempatSampah =
                await _context.TempatSampah.CountAsync();

            dashboard.TotalPetugas =
                await _context.Petugas.CountAsync();

            dashboard.TotalPengangkutanHariIni =
                await _context.RiwayatPengangkutan
                    .CountAsync(x => x.TanggalAngkut.Date == today);

            dashboard.TotalPerluDiangkut =
                await _context.TempatSampah
                    .CountAsync(x => x.VolumeSaatIni >= 80);

            dashboard.TempatSampahKosong =
                await _context.TempatSampah
                    .CountAsync(x => x.VolumeSaatIni < 40);

            dashboard.TempatSampahSetengah =
                await _context.TempatSampah
                    .CountAsync(x => x.VolumeSaatIni >= 40 &&
                                     x.VolumeSaatIni < 80);

            dashboard.TempatSampahPenuh =
                await _context.TempatSampah
                    .CountAsync(x => x.VolumeSaatIni >= 80);

            var total = dashboard.TotalTempatSampah;

            dashboard.PersenKosong =
                total == 0 ? 0 : Math.Round((double)dashboard.TempatSampahKosong / total * 100, 1);

            dashboard.PersenSetengah =
                total == 0 ? 0 : Math.Round((double)dashboard.TempatSampahSetengah / total * 100, 1);

            dashboard.PersenPenuh =
                total == 0 ? 0 : Math.Round((double)dashboard.TempatSampahPenuh / total * 100, 1);

            var labels = new List<string>();
            var data = new List<int>();

            for (int i = 6; i >= 0; i--)
            {
                var tanggal = DateTime.Today.AddDays(-i);

                labels.Add(tanggal.ToString("dd/MM"));

                var jumlah = await _context.RiwayatPengangkutan
                    .CountAsync(x => x.TanggalAngkut.Date == tanggal.Date);

                data.Add(jumlah);
            }

            dashboard.LabelPengangkutan = labels;
            dashboard.DataPengangkutan = data;

            dashboard.TempatSampahPrioritas =
 await _context.TempatSampah

 .Where(x => x.VolumeSaatIni >= 80)

 .OrderByDescending(x => x.VolumeSaatIni)

 .Take(5)

 .ToListAsync();

            return dashboard;
        }

    }
}