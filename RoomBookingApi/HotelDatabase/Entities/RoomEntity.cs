using RoomBookingApi.Enums;

namespace HotelDatabase.Entities;

public record RoomEntity
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public string Number { get; set; }
    
    public HotelEntity Hotel { get; set; }
    public RoomType Type { get; set; }
}