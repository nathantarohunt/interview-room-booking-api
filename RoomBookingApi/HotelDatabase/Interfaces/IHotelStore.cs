using RoomBooking.Common.Models;

namespace HotelDatabase.Interfaces;

public interface IHotelStore
{
    /**
     * TODO -
     * Hotels have 6 rooms
     * 3 room types - single, double, deluxe
     * Consider that people will want the same rooms throughout - does that affect DB design?
     */

    public HotelModel? RetrieveHotel(string hotelName);
    
    // TODO - business logic for determining which are suitable for the number of people should go elsewhere
    public IEnumerable<RoomModel> RetrieveRoomsInRange(DateTime startDate, DateTime endDate);
    
    // TODO - this returns booking number - will throw an exception if already booked
    public int CreateBooking(DateTime startDate, DateTime endDate, RoomModel room);
    
    public RoomBookingSlotModel? RetrieveBooking(Guid bookingReference);
}