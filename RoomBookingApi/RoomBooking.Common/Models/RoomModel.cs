using RoomBookingApi.Enums;

namespace RoomBooking.Common.Models;

public class RoomModel
{
    public int Id { get; init; }
    public int HotelId { get; init; }
    public required string Number { get; init; }
    
    public required HotelModel Hotel { get; init; }
    public RoomType Type { get; init; }
}