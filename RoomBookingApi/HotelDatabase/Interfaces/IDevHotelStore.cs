namespace HotelDatabase.Interfaces;

public interface IDevHotelStore
{
    public Task Seed();
    public Task Reset();
}