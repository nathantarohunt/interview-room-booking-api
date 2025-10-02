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

    public Task<Guid> CreateBooking(string hotelName, string roomNumber, DateTime startDate, DateTime endDate);
    
    public Task<BookingModel?> RetrieveBooking(Guid bookingReference);
}