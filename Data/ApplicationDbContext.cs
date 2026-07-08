using Microsoft.EntityFrameworkCore;
using MonitoringSampahSmartCity.Models;

namespace MonitoringSampahSmartCity.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TempatSampah> TempatSampah => Set<TempatSampah>();

        public DbSet<Petugas> Petugas => Set<Petugas>();

        public DbSet<RiwayatPengangkutan> RiwayatPengangkutan => Set<RiwayatPengangkutan>();

        public DbSet<User> User => Set<User>();
    }
}