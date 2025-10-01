using RoomBookingApi.Enums;

namespace RoomBooking.Common.Models;

public class RoomModel
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public string Number { get; set; }
    
    public HotelModel Hotel { get; set; }
    public RoomType Type { get; set; }
}