using HotelDatabase.Entities;
using RoomBookingApi.Enums;

namespace HotelDatabase.Extensions;

public static class QueryableEntityExtensions
{
    public static IQueryable<RoomEntity> WhereSuitableForGroupSize(this IQueryable<RoomEntity> roomQueryable, int groupSize)
    {
        // Assuming that deluxe is for 3+ people, like a suite
        if (groupSize == 1) return roomQueryable.Where(room => room.Type == RoomType.Single);
        if (groupSize == 2) return roomQueryable.Where(room => room.Type == RoomType.Single || room.Type == RoomType.Double);
        return roomQueryable;
    }
}