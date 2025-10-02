using HotelDatabase.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace RoomBookingApi.Controllers;

[ApiController]
[Route("api")]
public class HotelController(IHotelStore hotelStore) : ControllerBase
{
    /**
     * Find hotel by name - GET
     * Find available rooms between two dates for given number of people - GET
     * Book a room - POST - Idempotent
     * Find booking details based on booking reference - GET
     *
     * Dev functionality (maybe put this in another controller?)
     * Seed data - Can we use dependency injection? - POST - consider using autofixture in tests
     * Reset - Remove all data - DELETE
     */

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string hotelName)
    {
        var hotel = await hotelStore.RetrieveHotel(hotelName);
        return Ok(hotel);
    }
    
}