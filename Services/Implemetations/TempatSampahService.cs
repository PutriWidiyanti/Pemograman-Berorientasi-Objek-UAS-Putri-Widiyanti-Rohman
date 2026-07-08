using Microsoft.EntityFrameworkCore;
using MonitoringSampahSmartCity.Data;
using MonitoringSampahSmartCity.Models;

namespace MonitoringSampahSmartCity.Services.Implementations
{
    public class TempatSampahService : ITempatSampahService
    {
        private readonly ApplicationDbContext _context;

        public TempatSampahService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<TempatSampah>> GetAllAsync()
        {
            return await _context.TempatSampah.ToListAsync();
        }

        public async Task<TempatSampah?> GetByIdAsync(Guid id)
        {
            return await _context.TempatSampah.FindAsync(id);
        }

        public async Task CreateAsync(TempatSampah tempatSampah)
        {
            await _context.TempatSampah.AddAsync(tempatSampah);
            var result = await _context.SaveChangesAsync();

            Console.WriteLine(result);
        }

        public async Task UpdateAsync(TempatSampah model)
        {
            var data = await _context.TempatSampah.FindAsync(model.TempatSampahId);

            if (data == null)
                return;

            data.Nama = model.Nama;
            data.Lokasi = model.Lokasi;
            data.Kapasitas = model.Kapasitas;
            data.VolumeSaatIni = model.VolumeSaatIni;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var data = await _context.TempatSampah
                .FindAsync(id);

            if (data == null)
                return;

            _context.TempatSampah.Remove(data);

            await _context.SaveChangesAsync();
        }

        public Task AddAsync(TempatSampah data)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> IsExistAsync(string nama, string lokasi)
        {
            return await _context.TempatSampah
                .AnyAsync(x => x.Nama == nama && x.Lokasi == lokasi);
        }
    }
}