using HotelDatabase.Interfaces;
using HotelDatabase.Mapping;
using Microsoft.EntityFrameworkCore;
using RoomBooking.Common.Models;

namespace HotelDatabase;

internal class HotelStore(AppDbContext dbContext) : IHotelStore
{
    public async Task<HotelModel?> RetrieveHotel(string hotelName)
    {
        var result = await dbContext.Hotels.SingleOrDefaultAsync(hotel => hotel.Name == hotelName);

        return result?.ToModel();
    }

    public Task<IEnumerable<RoomModel>> RetrieveRoomsInRange(DateTime startDate, DateTime endDate)
    {
        throw new NotImplementedException();
    }

    public Task<int> CreateBooking(DateTime startDate, DateTime endDate, RoomModel room)
    {
        throw new NotImplementedException();
    }

    public Task<RoomBookingSlotModel?> RetrieveBooking(Guid bookingReference)
    {
        var matches = dbContext.Bookings.Where(booking => booking.BookingReference == bookingReference);
        
        throw new NotImplementedException();
        // TODO - aggregate matches.

       // return result?.ToModel();
    }
}