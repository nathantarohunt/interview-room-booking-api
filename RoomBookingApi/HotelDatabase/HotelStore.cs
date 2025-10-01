using HotelDatabase.Interfaces;
using RoomBookingApi.Models;

namespace HotelDatabase;

public class HotelStore(AppDbContext dbContext) : IHotelStore
{
    public HotelModel RetrieveHotel(string hotelName)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<RoomModel> RetrieveRoomsInRange(DateTime startDate, DateTime endDate)
    {
        throw new NotImplementedException();
    }

    public int CreateBooking(DateTime startDate, DateTime endDate, RoomModel room)
    {
        throw new NotImplementedException();
    }

    public BookingModel RetrieveBooking(Guid bookingReference)
    {
        throw new NotImplementedException();
    }
}