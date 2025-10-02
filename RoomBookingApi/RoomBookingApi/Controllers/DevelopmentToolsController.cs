using HotelDatabase.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace RoomBookingApi.Controllers;

[ApiController]
[Route("dev")]
public class DevelopmentToolsController(IDevHotelStore devHotelStore) : ControllerBase
{
    [HttpPost("seed")]
    public async Task<IActionResult> Seed()
    {
        await devHotelStore.Seed();
        
        return Ok();
    }

    [HttpDelete("reset")]
    public async Task<IActionResult> Reset()
    {
        await devHotelStore.Reset();
        
        return Ok();
    }
}