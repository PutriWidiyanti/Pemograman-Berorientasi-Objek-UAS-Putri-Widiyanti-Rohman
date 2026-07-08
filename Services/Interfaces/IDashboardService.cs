using MonitoringSampahSmartCity.Models;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync();
}