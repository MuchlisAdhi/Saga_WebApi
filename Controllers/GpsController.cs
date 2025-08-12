using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SidoAgung.WebApi.Hubs; 

[ApiController]
[Route("wongnormal/[controller]/[action]")]
public class GpsController : ControllerBase
{
    private readonly IHubContext<GpsHub> _hubContext;

    public GpsController(IHubContext<GpsHub> hubContext)
    {
        _hubContext = hubContext;
    }

    [HttpPost("broadcast")]
    public async Task<IActionResult> BroadcastLocation([FromBody] LocationDto location)
    {
        await _hubContext.Clients.All.SendAsync("ReceiveLocation", location.EmployeeKey, location.Latitude, location.Longitude);
        return Ok();
    }
}

public class LocationDto
{
    public Guid EmployeeKey { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
