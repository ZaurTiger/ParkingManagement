using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Parking_Project.Hubs;
using Parking_Project.Models;

namespace Parking_Project.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParkingController : ControllerBase
{
    private static List<ParkingSpot> _parkings = new()
    {
        new ParkingSpot
        {
            Id = 1, MallName = "Mega Alma-Ata", Lat = 43.20174942190806, Lng = 76.89289594907572, IsOccupied = false, FreeSpots = 120,
            TotalSpots = 120
        },

        new ParkingSpot
        {
            Id = 2, MallName = "Dostyk Plaza", Lat = 43.23361995497248, Lng = 76.95685178360269, IsOccupied = false, FreeSpots = 3,
            TotalSpots = 90
        },

        new ParkingSpot
        {
            Id = 3, MallName = "Esentai Mall", Lat = 43.21857033195154, Lng = 76.92763449545514, IsOccupied = false, FreeSpots = 45,
            TotalSpots = 200
        }
    };
    
    private readonly IHubContext<ParkingHub> _hubContext;

    public ParkingController(IHubContext<ParkingHub> hubContext)
    {
        _hubContext = hubContext;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_parkings);

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var spot = _parkings.FirstOrDefault(s => s.Id == id);
        return spot == null ? NotFound() : Ok(spot);
    }

    [HttpPost("{id}/occupy")]
    public async Task<IActionResult> OccupySpot(int id, [FromBody] string licensePlate)
    {
        var spot = _parkings.FirstOrDefault(s => s.Id == id);
        if (spot == null) return NotFound();
        if (spot.FreeSpots <= 0) return BadRequest();
        
        var existing = _parkings.FirstOrDefault(p => p.OccupiedByLicence == licensePlate);
        if (existing != null) return BadRequest("Car has already been parked");
        
        spot.FreeSpots--;
        if (spot.FreeSpots == 0) spot.IsOccupied = true;
        
        spot.OccupiedByLicence = licensePlate;
        
        await _hubContext.Clients.All.SendAsync("UpdateSpot", spot);
        
        return Ok(spot);
    }

    [HttpPost("{id}/release")]
    public async Task<IActionResult> ReleaseSpot(int id, [FromBody] string licensePlate)
    {
        var spot = _parkings.FirstOrDefault(s => s.Id == id);
        if (spot == null) return NotFound();
        if (spot.OccupiedByLicence != licensePlate) return BadRequest();
        
        spot.FreeSpots++;
        spot.IsOccupied = false;
        spot.OccupiedByLicence = null;
        
        await _hubContext.Clients.All.SendAsync("UpdateSpot", spot);
        
        return Ok(spot);
    }
}