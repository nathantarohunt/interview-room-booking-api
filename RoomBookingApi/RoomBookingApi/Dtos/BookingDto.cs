namespace RoomBookingApi.Dtos;

public class BookingDto
{
    public required string HotelName { get; set; }
    public required string RoomNumber { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}