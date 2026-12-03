using EmergencyMonitoring.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmergencyMonitoring.DAL;

public class MonitoringDbContext : DbContext
{
    public virtual DbSet<Sensor> Sensors => Set<Sensor>();
    public virtual DbSet<Operator> Operators => Set<Operator>();
    public virtual DbSet<Citizen> Citizens => Set<Citizen>();
    public virtual DbSet<EmergencyEvent> EmergencyEvents => Set<EmergencyEvent>();
    public virtual DbSet<AlertZone> AlertZones => Set<AlertZone>();
    public virtual DbSet<Notification> Notifications => Set<Notification>();

    public MonitoringDbContext() { }

    public MonitoringDbContext(DbContextOptions<MonitoringDbContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=emergency_monitoring.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EmergencyEvent>()
            .HasOne(e => e.AlertZone)
            .WithOne(z => z.EmergencyEvent)
            .HasForeignKey<AlertZone>(z => z.EmergencyEventId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
