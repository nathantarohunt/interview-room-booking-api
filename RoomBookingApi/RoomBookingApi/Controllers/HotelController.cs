using HotelDatabase.Interfaces;
using Microsoft.AspNetCore.Mvc;
using RoomBookingApi.Dtos;

namespace RoomBookingApi.Controllers;

[ApiController]
[Route("api")]
public class HotelController(IHotelStore hotelStore) : ControllerBase
{
    /**
     * Find hotel by name - GET
     * Find available rooms between two dates for given number of people - GET
     * Book a room - POST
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
    
    [HttpPost("booking")]
    public async Task<IActionResult> BookRoom(
        [FromBody] BookingDto bookingDto)
    {
        var bookingReference = await hotelStore.CreateBooking(
            bookingDto.HotelName,
            bookingDto.RoomNumber,
            bookingDto.StartDate,
            bookingDto.EndDate);
        return Ok(bookingReference);
    }
    
    
    [HttpGet("booking")]
    public async Task<IActionResult> RetrieveBooking(
        [FromQuery] Guid bookingReference)
    {
        var booking = await hotelStore.RetrieveBooking(bookingReference);
        
        if (booking is null) return NotFound();
        return Ok(booking);
    }
    
}