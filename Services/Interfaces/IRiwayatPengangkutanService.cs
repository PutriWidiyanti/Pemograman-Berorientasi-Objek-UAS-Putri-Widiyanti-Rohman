using MonitoringSampahSmartCity.Models;

public interface IRiwayatPengangkutanService
{
    Task<IEnumerable<RiwayatPengangkutan>> GetAllAsync();

    Task AddAsync(RiwayatPengangkutan data);

    Task UpdateAsync(RiwayatPengangkutan data);

    Task DeleteAsync(Guid id);

    Task<RiwayatPengangkutan?> GetByIdAsync(Guid id);

    Task CreateAsync(RiwayatPengangkutan model);
}