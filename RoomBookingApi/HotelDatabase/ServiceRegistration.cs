using HotelDatabase.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace HotelDatabase;

public static class ServiceRegistration
{
    public static void RegisterHotelDatabaseServices(this IServiceCollection services)
    {
        // TODO - set up an actual database
        // services.AddDbContext<AppDbContext>(options => ));
        services.AddScoped<IHotelStore, HotelStore>();
    }
}