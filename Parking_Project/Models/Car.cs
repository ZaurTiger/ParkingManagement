namespace Parking_Project.Models;

public class Car : Vehicle
{
    public override double CalculatePrice(TimeSpan duration) => duration.TotalHours * 200;
}