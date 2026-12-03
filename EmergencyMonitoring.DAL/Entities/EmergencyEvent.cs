namespace EmergencyMonitoring.DAL.Entities;

public class EmergencyEvent
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ThreatType { get; set; } = string.Empty;
    public double MeasuredValue { get; set; }
    public EventStatus Status { get; set; } = EventStatus.Registered;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int SensorId { get; set; }
    public Sensor? Sensor { get; set; }

    public int? OperatorId { get; set; }
    public Operator? Operator { get; set; }

    public AlertZone? AlertZone { get; set; }
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
