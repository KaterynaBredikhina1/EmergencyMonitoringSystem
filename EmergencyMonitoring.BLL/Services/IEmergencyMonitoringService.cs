using EmergencyMonitoring.DAL.Entities;

namespace EmergencyMonitoring.BLL.Services;

public interface IEmergencyMonitoringService
{
    Task<EmergencyEvent?> ProcessTelemetryAsync(int sensorId, double measuredValue);
    Task<EmergencyEvent> VerifyAndAlertAsync(int eventId, int operatorId, string districtName, double radiusKm, string instructionMessage);
    Task<EmergencyEvent> RejectFalseAlarmAsync(int eventId, int operatorId);
    Task<EmergencyEvent> UpdateEventStatusAsync(int eventId, EventStatus newStatus);
    Task<IEnumerable<EmergencyEvent>> GetActiveEventsAsync();
}
