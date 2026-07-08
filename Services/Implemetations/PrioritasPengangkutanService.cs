using Microsoft.EntityFrameworkCore;
using MonitoringSampahSmartCity.Data;

namespace MonitoringSampahSmartCity.Services.Implementations
{
    public class PrioritasPengangkutanService : IPrioritasPengangkutanService
    {
        private readonly ApplicationDbContext _context;

        public PrioritasPengangkutanService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<PrioritasPengangkutanViewModel>> GetPrioritasAsync()
        {
            var tempatSampah = await _context.TempatSampah.ToListAsync();

            List<PrioritasPengangkutanViewModel> hasil = new();

            foreach (var item in tempatSampah)
            {
                var terakhir = await _context.RiwayatPengangkutan

                    .Where(x => x.TempatSampahId == item.TempatSampahId)

                    .OrderByDescending(x => x.TanggalAngkut)

                    .FirstOrDefaultAsync();

                int hari = 30;

                if (terakhir != null)
                    hari = (DateTime.Today - terakhir.TanggalAngkut.Date).Days;

                double skor =

                    (item.VolumeSaatIni * 0.6)

                    +

                    (hari * 5 * 0.3)

                    +

                    ((double)item.Kapasitas / 100 * 0.1);

                hasil.Add(new PrioritasPengangkutanViewModel
                {

                    TempatSampahId = item.TempatSampahId,

                    Nama = item.Nama,

                    Lokasi = item.Lokasi,

                    Kapasitas = item.Kapasitas,

                    VolumeSaatIni = item.VolumeSaatIni,

                    TerakhirDiangkut = terakhir?.TanggalAngkut,

                    HariTidakDiangkut = hari,

                    SkorPrioritas = Math.Round(skor, 2),

                    Status = skor >= 80 ? "Prioritas Tinggi" :
                           skor >= 60 ? "Sedang" : "Normal"

                });

            }

            return hasil

                .OrderByDescending(x => x.SkorPrioritas)

                .ToList();
        }

        public async Task<PrioritasPengangkutanViewModel?> GetByIdAsync(Guid tempatSampahId)
        {
            var tempatSampah = await _context.TempatSampah
                .FirstOrDefaultAsync(x => x.TempatSampahId == tempatSampahId);

            if (tempatSampah == null)
                return null;

            var terakhir = await _context.RiwayatPengangkutan
                .Where(x => x.TempatSampahId == tempatSampahId)
                .OrderByDescending(x => x.TanggalAngkut)
                .FirstOrDefaultAsync();

            int hari = 30;

            if (terakhir != null)
                hari = (DateTime.Today - terakhir.TanggalAngkut.Date).Days;

            double skor =
                (tempatSampah.VolumeSaatIni * 0.6) +
                (hari * 5 * 0.3) +
                ((double)tempatSampah.Kapasitas / 100 * 0.1);

            return new PrioritasPengangkutanViewModel
            {
                TempatSampahId = tempatSampah.TempatSampahId,
                Nama = tempatSampah.Nama,
                Lokasi = tempatSampah.Lokasi,
                Kapasitas = tempatSampah.Kapasitas,
                VolumeSaatIni = tempatSampah.VolumeSaatIni,
                TerakhirDiangkut = terakhir?.TanggalAngkut,
                HariTidakDiangkut = hari,
                SkorPrioritas = Math.Round(skor, 2),
                Status = skor >= 80 ? "Prioritas Tinggi"
                       : skor >= 60 ? "Sedang"
                       : "Normal"
            };
        }

    }
}