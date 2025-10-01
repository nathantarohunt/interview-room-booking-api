namespace RoomBooking.Common.Models;

public class RoomBookingSlotModel
{
    public int Id { get; set; }
    
    public int RoomId { get; set; }
    public DateTime Date { get; set; }
    
    public RoomModel Room { get; set; }
        
    public Guid? BookingReference { get; set; }
}