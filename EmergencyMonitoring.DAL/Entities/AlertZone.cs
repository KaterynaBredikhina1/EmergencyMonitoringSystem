namespace EmergencyMonitoring.DAL.Entities;

public class AlertZone
{
    public int Id { get; set; }
    public string DistrictName { get; set; } = string.Empty;
    public double RadiusKm { get; set; }

    public int EmergencyEventId { get; set; }
    public EmergencyEvent? EmergencyEvent { get; set; }
}
