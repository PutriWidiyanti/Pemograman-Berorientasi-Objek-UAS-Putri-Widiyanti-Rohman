using Microsoft.EntityFrameworkCore;
using MonitoringSampahSmartCity.Data;
using MonitoringSampahSmartCity.Models;

namespace MonitoringSampahSmartCity.Services.Implementations
{
    public class PetugasService : IPetugasService
    {
        private readonly ApplicationDbContext _context;

        public PetugasService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Petugas>> GetAllAsync()
        {
            return await _context.Petugas.ToListAsync();
        }

        public async Task<Petugas?> GetByIdAsync(Guid id)
        {
            return await _context.Petugas.FindAsync(id);
        }

        public async Task CreateAsync(Petugas petugas)
        {
            await _context.Petugas.AddAsync(petugas);
            var result = await _context.SaveChangesAsync();

            Console.WriteLine(result);
        }

        public async Task UpdateAsync(Petugas model)
        {
            var data = await _context.Petugas.FindAsync(model.PetugasId);

            if (data == null)
                return;

            data.NamaPetugas = model.NamaPetugas;
            data.AreaKerja = model.AreaKerja;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var data = await _context.Petugas
                .FindAsync(id);

            if (data == null)
                return;

            _context.Petugas.Remove(data);

            await _context.SaveChangesAsync();
        }

        public Task AddAsync(Petugas data)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> IsExistAsync(string namaPetugas, string areaKerja)
        {
            return await _context.Petugas
                .AnyAsync(x => x.NamaPetugas == namaPetugas && x.AreaKerja == areaKerja);
        }
    }
}