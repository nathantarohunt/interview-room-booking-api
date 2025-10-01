using HotelDatabase.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelDatabase;

public static class ServiceRegistration
{
    public static void RegisterHotelDatabaseServices(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=hotel.db"));
        services.AddScoped<IHotelStore, HotelStore>();
    }

    public static void RegisterDevHotelDatabaseServices(this IServiceCollection services)
    {
        services.AddScoped<IDevHotelStore, DevHotelStore>();
    }
}