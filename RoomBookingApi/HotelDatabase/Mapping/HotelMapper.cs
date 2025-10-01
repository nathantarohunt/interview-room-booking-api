using HotelDatabase.Entities;
using RoomBooking.Common.Models;

namespace HotelDatabase.Mapping;

public static class HotelMapper
{
    public static HotelModel ToModel(this HotelEntity hotelEntity)
    {
        return new HotelModel()
        {
            Id = hotelEntity.Id,
            Name = hotelEntity.Name,
        };
    }
    
    public static HotelEntity ToEntity(this HotelModel hotelModel)
    {
        return new HotelEntity()
        {
            Id = hotelModel.Id,
            Name = hotelModel.Name,
        };
    }
    
    public static RoomModel ToModel(this RoomEntity roomEntity)
    {
        return new RoomModel()
        {
            Id = roomEntity.Id,
            HotelId = roomEntity.HotelId,
            Number = roomEntity.Number,
            Hotel = roomEntity.Hotel.ToModel(),
            Type = roomEntity.Type
        };
    }
    
    public static RoomEntity ToEntity(this RoomModel roomModel)
    {
        return new RoomEntity()
        {
            Id = roomModel.Id,
            HotelId = roomModel.HotelId,
            Number = roomModel.Number,
            Hotel = roomModel.Hotel.ToEntity(),
            Type = roomModel.Type
        };
    }

    public static RoomBookingSlotModel ToModel(this RoomBookingSlotEntity roomBookingSlotEntity)
    {
        return new RoomBookingSlotModel()
        {
            Id = roomBookingSlotEntity.Id,
            RoomId = roomBookingSlotEntity.RoomId,
            Date = roomBookingSlotEntity.Date,
            Room = roomBookingSlotEntity.Room.ToModel(),
            BookingReference = roomBookingSlotEntity.BookingReference,
        };
    }
    
    public static RoomBookingSlotEntity ToEntity(this RoomBookingSlotModel roomBookingSlotModel)
    {
        return new RoomBookingSlotEntity()
        {
            Id = roomBookingSlotModel.Id,
            RoomId = roomBookingSlotModel.RoomId,
            Date = roomBookingSlotModel.Date,
            Room = roomBookingSlotModel.Room.ToEntity(),
            BookingReference = roomBookingSlotModel.BookingReference,
        };
    }
}