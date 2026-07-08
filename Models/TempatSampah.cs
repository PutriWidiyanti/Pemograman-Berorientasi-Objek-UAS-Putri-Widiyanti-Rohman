using System.ComponentModel.DataAnnotations;
namespace MonitoringSampahSmartCity.Models;

public class TempatSampah : BaseEntity
{
    [Key]
    public Guid TempatSampahId { get; set; } = Guid.NewGuid();

    [Required]
    public string Nama { get; set; } = "";

    [Required]
    public string Lokasi { get; set; } = "";

    [Required]
    [Range(10, 5000, ErrorMessage = "Kapasitas harus antara 10 sampai 5000 liter.")]
    public int Kapasitas { get; set; }

    [Required]
    [Range(0, 100, ErrorMessage = "Volume harus antara 0 sampai 100%.")]
    public int VolumeSaatIni { get; set; }

    public string GetStatus()
    {
        if (VolumeSaatIni >= 80)
            return "Penuh";

        if (VolumeSaatIni >= 50)
            return "Setengah Penuh";

        return "Kosong";
    }
}