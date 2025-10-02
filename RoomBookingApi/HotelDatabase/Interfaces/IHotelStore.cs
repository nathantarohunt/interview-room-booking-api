using RoomBooking.Common.Models;

namespace HotelDatabase.Interfaces;

public interface IHotelStore
{
    public Task<HotelModel?> RetrieveHotel(string hotelName);
    
    public Task<IEnumerable<RoomModel>> RetrieveRoomsInDateRangeForGroup(
        int groupSize,
        DateTime startDate,
        DateTime endDate,
        string? hotelName);
    
    // TODO - this returns booking number - will throw an exception if already booked
    public Task<int> CreateBooking(DateTime startDate, DateTime endDate, RoomModel room);
    
    public Task<BookingModel?> RetrieveBooking(Guid bookingReference);
}