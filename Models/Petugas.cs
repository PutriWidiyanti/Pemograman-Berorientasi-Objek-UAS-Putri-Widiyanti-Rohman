using System.ComponentModel.DataAnnotations;
namespace MonitoringSampahSmartCity.Models;

public class Petugas : BaseEntity
{
    [Key]
    public Guid PetugasId { get; set; } = Guid.NewGuid();

    [Required]
    public string NamaPetugas { get; set; } = "";

    [Required]
    public string AreaKerja { get; set; } = "";
}