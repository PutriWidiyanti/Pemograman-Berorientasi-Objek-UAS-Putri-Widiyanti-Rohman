using MonitoringSampahSmartCity.Models;

public interface IUserService
{
    Task<User?> LoginAsync(string email, string password);

    Task CreateAsync(User user);

    Task<List<User>> GetAllAsync();

    Task<bool> IsExistAsync(string email);
}