using MonitoringSampahSmartCity.Models;

public class DashboardViewModel
{
    public int TotalTempatSampah { get; set; }

    public int TotalPetugas { get; set; }

    public int TotalPengangkutanHariIni { get; set; }

    public int TotalPerluDiangkut { get; set; }

    public int TempatSampahKosong { get; set; }

    public int TempatSampahSetengah { get; set; }

    public int TempatSampahPenuh { get; set; }

    public double PersenKosong { get; set; }

    public double PersenSetengah { get; set; }

    public double PersenPenuh { get; set; }

    public List<string> LabelPengangkutan { get; set; } = new();

    public List<int> DataPengangkutan { get; set; } = new();

    public List<string> LabelArea { get; set; } = new();

    public List<TempatSampah> TempatSampahPrioritas
    {
        get;
        set;
    }
= new();
}