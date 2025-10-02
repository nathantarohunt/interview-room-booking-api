using RoomBooking.Common.Models;

namespace HotelDatabase.Interfaces;

public interface IHotelStore
{
    public Task<HotelModel?> RetrieveHotel(string hotelName);
    
    // TODO - business logic for determining which are suitable for the number of people should go elsewhere
    public Task<IEnumerable<RoomModel>> RetrieveRoomsInDateRangeForGroup(
        int groupSize,
        DateTime startDate,
        DateTime endDate,
        string? hotelName);
    
    // TODO - this returns booking number - will throw an exception if already booked
    public Task<int> CreateBooking(DateTime startDate, DateTime endDate, RoomModel room);
    
    public Task<RoomBookingSlotModel?> RetrieveBooking(Guid bookingReference);
}