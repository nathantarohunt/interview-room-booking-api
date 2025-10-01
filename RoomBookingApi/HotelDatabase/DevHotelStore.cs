using HotelDatabase.Entities;
using HotelDatabase.Interfaces;
using Microsoft.EntityFrameworkCore;
using RoomBookingApi.Enums;

namespace HotelDatabase;

public class DevHotelStore(AppDbContext dbContext) : IDevHotelStore
{
    private readonly Random randomGenerator = new();
    
    private const int numHotelsToSeed = 5;
    private const int numRoomsPerHotel = 6;
    private const int numBookings = 30;
    
    public async Task Seed()
    {
        await dbContext.Database.MigrateAsync();
        await Reset();
        for (int i = 0; i < numHotelsToSeed; i++)
        {
            var hotel = SeedHotel(i);
            dbContext.Hotels.Add(hotel);
        }
        
        await dbContext.SaveChangesAsync();
    }
    
    public async Task Reset()
    {
        dbContext.Hotels.RemoveRange(dbContext.Hotels);
        dbContext.Rooms.RemoveRange(dbContext.Rooms);
        dbContext.Bookings.RemoveRange(dbContext.Bookings);
        await dbContext.SaveChangesAsync();
    }

    private HotelEntity SeedHotel(int hotelNumber)
    {
        var hotel = new HotelEntity()
        {
            Name = "Hotel " + hotelNumber,
        };

        for (int i = 0; i < numRoomsPerHotel; i++)
        {
            var room = SeedRoom(i);
            room.Hotel = hotel;
            dbContext.Rooms.Add(room);
        }

        return hotel;
    }

    private RoomEntity SeedRoom(int roomNumber)
    {
        var room = new RoomEntity()
        {
            Number = roomNumber.ToString(),
            Type = GetRandomRoomType()
        };

        for (int i = 0; i < numBookings; i++)
        {
            var roomBookingSlot = SeedRoomBookingSlot(i);
            roomBookingSlot.Room = room;
            dbContext.Bookings.Add(roomBookingSlot);
        }

        return room;
    }

    private RoomBookingSlotEntity SeedRoomBookingSlot(int bookingSlotNumber)
    {
        var bookingSlot = new RoomBookingSlotEntity()
        {
            BookingReference = randomGenerator.Next(0, 2) == 0 ? Guid.NewGuid() : null,
            Date = new DateTime(2025, 10, 01) + TimeSpan.FromDays(bookingSlotNumber),
        };

        return bookingSlot;
    }

    private RoomType GetRandomRoomType()
    {
        var values = Enum.GetValues<RoomType>();
        return values[randomGenerator.Next(0, values.Length)];
    }
}