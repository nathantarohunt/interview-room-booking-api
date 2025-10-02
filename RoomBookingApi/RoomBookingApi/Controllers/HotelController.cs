using HotelDatabase.Interfaces;
using Microsoft.AspNetCore.Mvc;
using RoomBookingApi.Dtos;

namespace RoomBookingApi.Controllers;

[ApiController]
[Route("api")]
public class HotelController(IHotelStore hotelStore) : ControllerBase
{
    
    /// <summary>
    /// Retrieves hotel information by name.
    /// </summary>
    /// <param name="hotelName">The name of the hotel</param>
    /// <returns>The matching hotel details, if found.</returns>
    [HttpGet("hotel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetHotel([FromQuery] string hotelName)
    {
        var hotel = await hotelStore.RetrieveHotel(hotelName);
        
        if (hotel is null) return NotFound();
        return Ok(hotel);
    }
    
    /// <summary>
    /// Retrieve all potential rooms which are suitable for the size of the group within the date range,
    /// and optionally the hotel.
    /// </summary>
    /// <param name="hotelName">Optional hotel name filter</param>
    /// <param name="numPeople">Number of people that require room(s)</param>
    /// <param name="startDate">Start date for the booking range</param>
    /// <param name="endDate">End date of the booking range</param>
    /// <returns>All unbooked rooms matching the criteria</returns>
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
    
    /// <summary>
    /// Creates a booking at a given hotel room between the given dates (inclusive).
    /// </summary>
    /// <param name="bookingDto">An object containing information on the booking to be created</param>
    /// <returns>The booking reference GUID for the created booking</returns>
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
    
    /// <summary>
    /// Retrieves a booking with a given reference GUID.
    /// </summary>
    /// <param name="bookingReference">The GUID that uniquely identifies the booking reference.</param>
    /// <returns>The matching booking details, if found.</returns>
    [HttpGet("booking")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RetrieveBooking(
        [FromQuery] Guid bookingReference)
    {
        var booking = await hotelStore.RetrieveBooking(bookingReference);
        
        if (booking is null) return NotFound();
        return Ok(booking);
    }
    
}