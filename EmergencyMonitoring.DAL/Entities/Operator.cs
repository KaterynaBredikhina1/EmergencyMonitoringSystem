namespace EmergencyMonitoring.DAL.Entities;

public class Operator
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string ShiftCode { get; set; } = string.Empty;

    public ICollection<EmergencyEvent> VerifiedEvents { get; set; } = new List<EmergencyEvent>();
}
