using EmergencyMonitoring.DAL.Entities;
using EmergencyMonitoring.DAL.Repositories;

namespace EmergencyMonitoring.DAL.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    IRepository<Sensor> Sensors { get; }
    IRepository<Operator> Operators { get; }
    ICitizenRepository Citizens { get; }
    IEmergencyEventRepository EmergencyEvents { get; }
    IRepository<AlertZone> AlertZones { get; }
    IRepository<Notification> Notifications { get; }

    Task<int> SaveAsync();
}
