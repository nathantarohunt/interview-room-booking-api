using HotelDatabase.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace RoomBookingApi.Controllers;

[ApiController]
[Route("api")]
public class HotelController(IHotelStore hotelStore) : ControllerBase
{
    // todo - consider just having the hotel store directly - we might not need an intermediate service
    /**
     * Find hotel by name - GET
     * Find available rooms between two dates for given number of people - GET
     * Book a room - POST - Idempotent
     * Find booking details based on booking reference - GET
     */

    [HttpGet("hotel")]
    public async Task<IActionResult> GetHotel([FromQuery] string hotelName)
    {
        var hotel = await hotelStore.RetrieveHotel(hotelName);
        return Ok(hotel);
    }
    
    [HttpGet("rooms")]
    public async Task<IActionResult> GetPotentialRooms(
        [FromQuery] string? hotelName,
        [FromQuery] int numPeople,
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        var possibleRooms = await hotelStore.RetrieveRoomsInDateRangeForGroup(numPeople, startDate, endDate, hotelName);
        return Ok(possibleRooms);
    }
    
    // [HttpPost("booking")]
    // public async Task<IActionResult> BookRoom(
    //     [FromQuery] string hotelName,
    //     [FromQuery] string roomNumber,
    //     [FromQuery] DateTime startDate,
    //     [FromQuery] DateTime endDate)
    // {
    //     var possibleRooms = await hotelStore.RetrieveRoomsInDateRangeForGroup(numPeople, startDate, endDate, hotelName);
    //     return Ok(possibleRooms);
    // }
    //
    // [HttpGet("booking")]
    // public async Task<IActionResult> RetrieveBooking(
    //     [FromQuery] Guid bookingReference)
    // {
    //     var possibleRooms = await hotelStore.RetrieveRoomsInDateRangeForGroup(numPeople, startDate, endDate, hotelName);
    //     return Ok(possibleRooms);
    // }
    
}