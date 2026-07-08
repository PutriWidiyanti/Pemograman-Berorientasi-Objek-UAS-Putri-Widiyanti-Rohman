using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MonitoringSampahSmartCity.Models;

public class RiwayatPengangkutan : BaseEntity
{
    [Key]
    public Guid RiwayatPengangkutanId { get; set; } = Guid.NewGuid();

    public DateTime TanggalAngkut { get; set; }

    public Guid TempatSampahId { get; set; }

    public Guid PetugasId { get; set; }

    [ForeignKey(nameof(TempatSampahId))]
    public TempatSampah? TempatSampah { get; set; }

    [ForeignKey(nameof(PetugasId))]
    public Petugas? Petugas { get; set; }
}