public class PrioritasPengangkutanViewModel
{
    public Guid TempatSampahId { get; set; }

    public string Nama { get; set; } = "";

    public string Lokasi { get; set; } = "";

    public int Kapasitas { get; set; }

    public int VolumeSaatIni { get; set; }

    public DateTime? TerakhirDiangkut { get; set; }

    public int HariTidakDiangkut { get; set; }

    public double SkorPrioritas { get; set; }

    public string Status { get; set; } = "";
}