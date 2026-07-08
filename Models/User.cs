using System.ComponentModel.DataAnnotations;
namespace MonitoringSampahSmartCity.Models;

public class User : BaseEntity
{
    [Key]
    public Guid UserId { get; set; } = Guid.NewGuid();

    public string Nama { get; set; } = "";

    public string Email { get; set; } = "";

    public string Password { get; set; } = "";

    public string Role { get; set; } = "";

    public bool IsActive { get; set; }
}