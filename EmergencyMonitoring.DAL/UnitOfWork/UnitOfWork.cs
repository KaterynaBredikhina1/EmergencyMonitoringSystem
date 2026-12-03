using EmergencyMonitoring.DAL.Entities;
using EmergencyMonitoring.DAL.Repositories;

namespace EmergencyMonitoring.DAL.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly MonitoringDbContext _context;

    public IRepository<Sensor> Sensors { get; }
    public IRepository<Operator> Operators { get; }
    public ICitizenRepository Citizens { get; }
    public IEmergencyEventRepository EmergencyEvents { get; }
    public IRepository<AlertZone> AlertZones { get; }
    public IRepository<Notification> Notifications { get; }

    public UnitOfWork(MonitoringDbContext context)
    {
        _context = context;
        Sensors = new Repository<Sensor>(context);
        Operators = new Repository<Operator>(context);
        Citizens = new CitizenRepository(context);
        EmergencyEvents = new EmergencyEventRepository(context);
        AlertZones = new Repository<AlertZone>(context);
        Notifications = new Repository<Notification>(context);
    }

    public async Task<int> SaveAsync() => await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}
