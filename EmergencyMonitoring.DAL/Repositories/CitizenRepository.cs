using EmergencyMonitoring.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmergencyMonitoring.DAL.Repositories;

public interface ICitizenRepository : IRepository<Citizen>
{
    Task<IEnumerable<Citizen>> GetByDistrictAsync(string district);
}

public class CitizenRepository : Repository<Citizen>, ICitizenRepository
{
    public CitizenRepository(MonitoringDbContext context) : base(context) { }

    public async Task<IEnumerable<Citizen>> GetByDistrictAsync(string district)
    {
        var allCitizens = await _dbSet.ToListAsync();
        return allCitizens
            .Where(c => string.Equals(c.District, district, StringComparison.OrdinalIgnoreCase));
    }
}
