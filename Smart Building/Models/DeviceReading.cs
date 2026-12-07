namespace Smart_Building.Models;

public class DeviceReading
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public DateTime Ts { get; set; }
    public decimal Value { get; set; }
    public string Unit { get; set; } = string.Empty;

    public Device Device { get; set; } = null!;
}