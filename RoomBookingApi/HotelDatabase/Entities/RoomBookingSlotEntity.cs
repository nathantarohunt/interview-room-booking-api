namespace HotelDatabase.Entities;

public record RoomBookingSlotEntity
{
    public int Id { get; set; }
    
    public int RoomId { get; set; }
    public DateTime Date { get; set; }
    
    public RoomEntity Room { get; set; }
        
    public Guid? BookingReference { get; set; }
}