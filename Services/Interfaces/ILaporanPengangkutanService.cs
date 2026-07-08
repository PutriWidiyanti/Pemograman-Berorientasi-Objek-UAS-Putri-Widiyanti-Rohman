using MonitoringSampahSmartCity.Models;

public interface ILaporanPengangkutanService
{
    Task<List<RiwayatPengangkutan>> GetLaporanAsync(
    DateTime? tanggalMulai,
    DateTime? tanggalSelesai);
}