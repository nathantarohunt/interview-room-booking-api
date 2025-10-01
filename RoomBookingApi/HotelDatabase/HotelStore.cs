using HotelDatabase.Interfaces;
using HotelDatabase.Mapping;
using RoomBooking.Common.Models;

namespace HotelDatabase;

internal class HotelStore(AppDbContext dbContext) : IHotelStore
{
    public HotelModel? RetrieveHotel(string hotelName)
    {
        var result = dbContext.Hotels.SingleOrDefault(hotel => hotel.Name == hotelName);

        return result?.ToModel();
    }

    public IEnumerable<RoomModel> RetrieveRoomsInRange(DateTime startDate, DateTime endDate)
    {
        throw new NotImplementedException();
    }

    public int CreateBooking(DateTime startDate, DateTime endDate, RoomModel room)
    {
        throw new NotImplementedException();
    }

    public RoomBookingSlotModel? RetrieveBooking(Guid bookingReference)
    {
        var matches = dbContext.Bookings.Where(booking => booking.BookingReference == bookingReference);
        
        throw new NotImplementedException();
        // TODO - aggregate matches.

       // return result?.ToModel();
    }
}