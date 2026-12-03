using EmergencyMonitoring.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmergencyMonitoring.DAL.Repositories;

public interface IEmergencyEventRepository : IRepository<EmergencyEvent>
{
    Task<IEnumerable<EmergencyEvent>> GetActiveEventsAsync();
    Task<EmergencyEvent?> GetEventWithDetailsAsync(int id);
}

public class EmergencyEventRepository : Repository<EmergencyEvent>, IEmergencyEventRepository
{
    public EmergencyEventRepository(MonitoringDbContext context) : base(context) { }

    public async Task<IEnumerable<EmergencyEvent>> GetActiveEventsAsync() =>
        await _dbSet
            .Include(e => e.Sensor)
            .Include(e => e.AlertZone)
            .Where(e => e.Status == EventStatus.Active)
            .ToListAsync();

    public async Task<EmergencyEvent?> GetEventWithDetailsAsync(int id) =>
        await _dbSet
            .Include(e => e.Sensor)
            .Include(e => e.Operator)
            .Include(e => e.AlertZone)
            .Include(e => e.Notifications)
            .FirstOrDefaultAsync(e => e.Id == id);
}
