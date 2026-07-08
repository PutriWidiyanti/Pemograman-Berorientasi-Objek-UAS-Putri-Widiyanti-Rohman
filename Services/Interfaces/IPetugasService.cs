using MonitoringSampahSmartCity.Models;

public interface IPetugasService
{
    Task<List<Petugas>> GetAllAsync();

    Task AddAsync(Petugas data);

    Task UpdateAsync(Petugas data);

    Task DeleteAsync(Guid id);

    Task<Petugas?> GetByIdAsync(Guid id);

    Task CreateAsync(Petugas model);

    Task<bool> IsExistAsync(string namaPetugas, string areaKerja);
}