using EmergencyMonitoring.DAL.Entities;
using EmergencyMonitoring.DAL.UnitOfWork;

namespace EmergencyMonitoring.BLL.Services;

public class EmergencyMonitoringService : IEmergencyMonitoringService
{
    private readonly IUnitOfWork _unitOfWork;

    public EmergencyMonitoringService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // 1. Автоматичне виявлення загрози за телеметрією датчика (кроки 1-3 сценарію SC-01)
    public async Task<EmergencyEvent?> ProcessTelemetryAsync(int sensorId, double measuredValue)
    {
        var sensor = await _unitOfWork.Sensors.GetByIdAsync(sensorId)
            ?? throw new ArgumentException($"Датчик з ID {sensorId} не знайдено.");

        if (measuredValue <= sensor.ThresholdValue)
        {
            return null; // Показник у межах норми
        }

        var emergencyEvent = new EmergencyEvent
        {
            Title = $"Перевищення порогу на датчику {sensor.Code} ({sensor.Location})",
            ThreatType = sensor.SensorType,
            MeasuredValue = measuredValue,
            Status = EventStatus.Registered,
            SensorId = sensor.Id,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.EmergencyEvents.AddAsync(emergencyEvent);
        await _unitOfWork.SaveAsync();

        return emergencyEvent;
    }

    // 2. Верифікація оператором, створення зони ураження та масове оповіщення (кроки 4-9 сценарію SC-01)
    public async Task<EmergencyEvent> VerifyAndAlertAsync(
        int eventId,
        int operatorId,
        string districtName,
        double radiusKm,
        string instructionMessage)
    {
        var emergencyEvent = await _unitOfWork.EmergencyEvents.GetByIdAsync(eventId)
            ?? throw new ArgumentException($"Подію з ID {eventId} не знайдено.");

        var operatorEntity = await _unitOfWork.Operators.GetByIdAsync(operatorId)
            ?? throw new ArgumentException($"Оператора з ID {operatorId} не знайдено.");

        emergencyEvent.OperatorId = operatorEntity.Id;
        emergencyEvent.Status = EventStatus.Active;

        var alertZone = new AlertZone
        {
            DistrictName = districtName,
            RadiusKm = radiusKm,
            EmergencyEventId = emergencyEvent.Id
        };
        await _unitOfWork.AlertZones.AddAsync(alertZone);

        // Таргетований пошук мешканців у зоні ураження та формування сповіщень
        var affectedCitizens = await _unitOfWork.Citizens.GetByDistrictAsync(districtName);
        foreach (var citizen in affectedCitizens)
        {
            var notification = new Notification
            {
                Channel = "Push / SMS",
                MessageText = $"УВАГА! {emergencyEvent.Title}. {instructionMessage}",
                IsDelivered = true,
                SentAt = DateTime.UtcNow,
                EmergencyEventId = emergencyEvent.Id,
                CitizenId = citizen.Id
            };
            await _unitOfWork.Notifications.AddAsync(notification);
        }

        _unitOfWork.EmergencyEvents.Update(emergencyEvent);
        await _unitOfWork.SaveAsync();

        return (await _unitOfWork.EmergencyEvents.GetEventWithDetailsAsync(eventId))!;
    }

    // 3. Альтернативний потік А1: відхилення хибного спрацьовування датчика
    public async Task<EmergencyEvent> RejectFalseAlarmAsync(int eventId, int operatorId)
    {
        var emergencyEvent = await _unitOfWork.EmergencyEvents.GetByIdAsync(eventId)
            ?? throw new ArgumentException($"Подію з ID {eventId} не знайдено.");

        emergencyEvent.OperatorId = operatorId;
        emergencyEvent.Status = EventStatus.Rejected;

        _unitOfWork.EmergencyEvents.Update(emergencyEvent);
        await _unitOfWork.SaveAsync();

        return emergencyEvent;
    }

    // 4. Зміна стану події (Localized -> Closed)
    public async Task<EmergencyEvent> UpdateEventStatusAsync(int eventId, EventStatus newStatus)
    {
        var emergencyEvent = await _unitOfWork.EmergencyEvents.GetByIdAsync(eventId)
            ?? throw new ArgumentException($"Подію з ID {eventId} не знайдено.");

        emergencyEvent.Status = newStatus;
        _unitOfWork.EmergencyEvents.Update(emergencyEvent);
        await _unitOfWork.SaveAsync();

        return emergencyEvent;
    }

    public async Task<IEnumerable<EmergencyEvent>> GetActiveEventsAsync() =>
        await _unitOfWork.EmergencyEvents.GetActiveEventsAsync();
}
