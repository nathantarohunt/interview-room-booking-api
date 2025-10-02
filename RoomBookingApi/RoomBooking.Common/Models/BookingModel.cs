namespace RoomBooking.Common.Models;

public class BookingModel
{
    // todo - consider restricting get and set more
    public string HotelName { get; set; }
    public string RoomNumber { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public BookingModel(IEnumerable<RoomBookingSlotModel> bookedSlots)
    {
        var room = bookedSlots.First().Room;
        HotelName = room.Hotel.Name;
        RoomNumber = room.Number;

        var orderedSlots = bookedSlots.OrderBy(slot => slot.Date).ToList();
        StartDate = orderedSlots.First().Date;
        EndDate = orderedSlots.Last().Date;
    }
    
}