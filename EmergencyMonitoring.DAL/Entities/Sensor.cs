namespace EmergencyMonitoring.DAL.Entities;

public class Sensor
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string SensorType { get; set; } = string.Empty;
    public double ThresholdValue { get; set; }
    public string Location { get; set; } = string.Empty;

    public ICollection<EmergencyEvent> Events { get; set; } = new List<EmergencyEvent>();
}
