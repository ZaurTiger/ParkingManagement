namespace Parking_Project.Models;

public abstract class Vehicle
{
    public string LicensePlate { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public DateTime EntryTime { get; set; }
    public abstract double CalculatePrice(TimeSpan duration);
}