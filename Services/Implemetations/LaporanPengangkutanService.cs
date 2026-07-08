using Microsoft.EntityFrameworkCore;
using MonitoringSampahSmartCity.Data;
using MonitoringSampahSmartCity.Models;

namespace MonitoringSampahSmartCity.Services.Implementations
{
    public class LaporanPengangkutanService : ILaporanPengangkutanService
    {
        private readonly ApplicationDbContext _context;

        public LaporanPengangkutanService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<RiwayatPengangkutan>> GetLaporanAsync(
            DateTime? tanggalMulai,
            DateTime? tanggalSelesai)
        {
            var query = _context.RiwayatPengangkutan
                .Include(x => x.TempatSampah)
                .Include(x => x.Petugas)
                .AsQueryable();

            if (tanggalMulai.HasValue)
            {
                query = query.Where(x => x.TanggalAngkut >= tanggalMulai);
            }

            if (tanggalSelesai.HasValue)
            {
                query = query.Where(x => x.TanggalAngkut <= tanggalSelesai);
            }

            return await query
                .OrderByDescending(x => x.TanggalAngkut)
                .ToListAsync();
        }
    }
}