namespace HotelDatabase.Entities;

public class BookingEntity
{
    public int Id { get; set; }
    
    public int RoomId { get; set; }
    public DateTime Date { get; set; }
    
    public RoomEntity Room { get; set; }
        
    public Guid? BookingReference { get; set; }
}