using Microsoft.EntityFrameworkCore;
using MonitoringSampahSmartCity.Data;
using MonitoringSampahSmartCity.Models;

namespace MonitoringSampahSmartCity.Services.Implementations
{
    public class RiwayatPengangkutanService : IRiwayatPengangkutanService
    {
        private readonly ApplicationDbContext _context;

        public RiwayatPengangkutanService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RiwayatPengangkutan>> GetAllAsync()
        {
            return await _context.RiwayatPengangkutan
                .Include(x => x.Petugas)
                .Include(x => x.TempatSampah)
                .ToListAsync();
        }

        public async Task<RiwayatPengangkutan?> GetByIdAsync(Guid id)
        {
            return await _context.RiwayatPengangkutan
                .Include(x => x.Petugas)
                .Include(x => x.TempatSampah)
                .FirstOrDefaultAsync(x => x.RiwayatPengangkutanId == id);
        }

        public async Task CreateAsync(RiwayatPengangkutan riwayatPengangkutan)
        {
            await _context.RiwayatPengangkutan.AddAsync(riwayatPengangkutan);
            var result = await _context.SaveChangesAsync();

            Console.WriteLine(result);
        }

        public async Task UpdateAsync(RiwayatPengangkutan model)
        {
            var data = await _context.RiwayatPengangkutan
        .FirstOrDefaultAsync(x => x.RiwayatPengangkutanId == model.RiwayatPengangkutanId);

            if (data == null)
                return;

            data.TanggalAngkut = model.TanggalAngkut;
            data.PetugasId = model.PetugasId;
            data.TempatSampahId = model.TempatSampahId;

            _context.RiwayatPengangkutan.Update(data);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var data = await _context.RiwayatPengangkutan
                .FindAsync(id);

            if (data == null)
                return;

            _context.RiwayatPengangkutan.Remove(data);

            await _context.SaveChangesAsync();
        }

        public Task AddAsync(RiwayatPengangkutan data)
        {
            throw new NotImplementedException();
        }

    }
}