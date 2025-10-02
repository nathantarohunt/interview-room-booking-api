using HotelDatabase.Entities;
using HotelDatabase.Extensions;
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

    public async Task<Guid> CreateBooking(string hotelName, string roomNumber, DateTime startDate, DateTime endDate)
    {
        // Use a transaction to avoid race condition with multiple simultaneous bookings
        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        
        var numberOfDaysRequired = (endDate - startDate).Days;
        
        var availableBookingSlots = await dbContext.Bookings
            .Where(bookingSlot => bookingSlot.Room.Hotel.Name == hotelName)
            .Where(bookingSlot => bookingSlot.Room.Number == roomNumber)
            .Where(bookingSlot => bookingSlot.Date >= startDate && bookingSlot.Date <= endDate)
            .Where(bookingSlot => bookingSlot.BookingReference == null)
            .ToListAsync();
        
        if (availableBookingSlots.Count < numberOfDaysRequired)
            throw new InvalidOperationException("Bookings cannot be created in a booked period.");

        var bookingReference = Guid.NewGuid();
        availableBookingSlots.ForEach(bookingSlot => bookingSlot.BookingReference = bookingReference);
        
        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();

        return bookingReference;
    }

    public async Task<BookingModel?> RetrieveBooking(Guid bookingReference)
    {
        var matches = await dbContext.Bookings
            .Include(booking => booking.Room)
            .Include(booking => booking.Room.Hotel)
            .Where(booking => booking.BookingReference == bookingReference)
            .ToListAsync();
        
        var matchingBookingSlotModels = 
            matches.Select(bookingSlot => bookingSlot.ToModel()).ToList();

        return matches.Count != 0 ? new BookingModel(matchingBookingSlotModels) : null;
    }
    
}