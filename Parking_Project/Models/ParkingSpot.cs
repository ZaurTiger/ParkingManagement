namespace Parking_Project.Models;

public class ParkingSpot
{
    public int Id { get; set; }
    public string MallName { get; set; } = string.Empty;
    public double Lat  { get; set; }
    public double Lng { get; set; }
    public bool IsOccupied { get; set; }
    public string? OccupiedByLicence { get; set; }
    public int TotalSpots { get; set; }
    public int FreeSpots { get; set; }
}