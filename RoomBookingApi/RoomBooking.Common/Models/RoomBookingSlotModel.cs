namespace RoomBooking.Common.Models;

public class RoomBookingSlotModel
{
    public int Id { get; init; }
    
    public int RoomId { get; init; }
    public DateTime Date { get; init; }
    
    public required RoomModel Room { get; init; }
        
    public Guid? BookingReference { get; init; }
}