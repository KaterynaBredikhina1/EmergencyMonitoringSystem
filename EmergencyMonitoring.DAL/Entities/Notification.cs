namespace EmergencyMonitoring.DAL.Entities;

public class Notification
{
    public int Id { get; set; }
    public string Channel { get; set; } = string.Empty;
    public string MessageText { get; set; } = string.Empty;
    public bool IsDelivered { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    public int EmergencyEventId { get; set; }
    public EmergencyEvent? EmergencyEvent { get; set; }

    public int CitizenId { get; set; }
    public Citizen? Citizen { get; set; }
}
