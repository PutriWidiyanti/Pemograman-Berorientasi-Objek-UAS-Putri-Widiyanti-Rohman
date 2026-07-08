namespace MonitoringSampahSmartCity.Models;

public abstract class BaseEntity
{

    public int CreatedAt { get; set; }

    public DateTime CreatedTime { get; set; } = DateTime.Now;

    public int UpdatedAt { get; set; }

    public DateTime UpdatedTime { get; set; } = DateTime.Now;

    public int DeletedAt { get; set; }

    public DateTime DeletedTime { get; set; } = DateTime.Now;
}