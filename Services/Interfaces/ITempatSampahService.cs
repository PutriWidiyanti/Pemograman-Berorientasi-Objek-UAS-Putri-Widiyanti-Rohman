using MonitoringSampahSmartCity.Models;

public interface ITempatSampahService
{
    Task<List<TempatSampah>> GetAllAsync();

    Task AddAsync(TempatSampah data);

    Task UpdateAsync(TempatSampah data);

    Task DeleteAsync(Guid id);

    Task<TempatSampah?> GetByIdAsync(Guid id);

    Task CreateAsync(TempatSampah model);

    Task<bool> IsExistAsync(string nama, string lokasi);
}