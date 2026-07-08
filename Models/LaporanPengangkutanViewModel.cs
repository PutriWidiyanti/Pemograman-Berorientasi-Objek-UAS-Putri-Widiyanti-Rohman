using MonitoringSampahSmartCity.Models;

public class LaporanPengangkutanViewModel
{
    public DateTime? TanggalMulai { get; set; }

    public DateTime? TanggalSelesai { get; set; }

    public List<RiwayatPengangkutan> Data { get; set; } = new();
}