using HotelDatabase.Entities;
using HotelDatabase.Extensions;
using HotelDatabase.Interfaces;
using HotelDatabase.Mapping;
using Microsoft.EntityFrameworkCore;
using RoomBooking.Common.Models;

namespace HotelDatabase;

internal class HotelStore(AppDbContext dbContext) : IHotelStore
{
    // todo - consider making this more flexible?
    public async Task<HotelModel?> RetrieveHotel(string hotelName)
    {
        var result = await dbContext.Hotels.SingleOrDefaultAsync(hotel => hotel.Name == hotelName);

        return result?.ToModel();
    }

    public async Task<IEnumerable<RoomModel>> RetrieveRoomsInDateRangeForGroup(int groupSize, DateTime startDate, DateTime endDate, string? hotelName = null)
    {
        IQueryable<RoomBookingSlotEntity> queryable = dbContext.Bookings;
        
        if (hotelName is not null) queryable = queryable.Where(bookingSlot => bookingSlot.Room.Hotel.Name == hotelName);
        
        var numberOfDaysRequired = (endDate - startDate).Days;

        var availableRoomIds =
            await queryable
                .Where(bookingSlot => bookingSlot.Date >= startDate && bookingSlot.Date <= endDate)
                .Where(bookingSlot => bookingSlot.BookingReference == null)
                .GroupBy(bookingSlot => bookingSlot.RoomId)
                .Where(roomBookingGrouping => roomBookingGrouping.Count() == numberOfDaysRequired)
                .Select(roomBookingGrouping => roomBookingGrouping.Key)
                .ToListAsync();
        
        var matchingRooms =
            await dbContext.Rooms
                .Include(room => room.Hotel)
                .Where(room => availableRoomIds.Contains(room.Id))
                .WhereSuitableForGroupSize(groupSize)
                .ToListAsync();

        var matchingRoomModels = matchingRooms.Select(room => room.ToModel()).ToList();
        return matchingRoomModels;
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