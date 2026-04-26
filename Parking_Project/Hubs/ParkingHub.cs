using Microsoft.AspNetCore.SignalR;
using Parking_Project.Models;

namespace Parking_Project.Hubs;

public class ParkingHub : Hub
{
    public async Task UpdateParkingStatus(ParkingSpot spot)
    {
        await Clients.All.SendAsync("UpdateParkingStatus", spot);
    }
}