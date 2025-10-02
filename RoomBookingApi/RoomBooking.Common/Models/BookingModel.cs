namespace RoomBooking.Common.Models;

public class BookingModel
{
    public string HotelName { get; init; }
    public string RoomNumber { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }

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