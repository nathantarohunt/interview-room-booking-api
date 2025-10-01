using HotelDatabase.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelDatabase;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<HotelEntity> Hotels { get; set; }
    public DbSet<BookingEntity> Bookings { get; set; }
    public DbSet<RoomEntity> Rooms { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Keys
        modelBuilder.Entity<HotelEntity>()
            .HasKey(hotel => hotel.Id);

        modelBuilder.Entity<RoomEntity>()
            .HasKey(room => room.Id);

        modelBuilder.Entity<BookingEntity>()
            .HasKey(booking => booking.Id);
        
        // Relationships
        modelBuilder.Entity<RoomEntity>()
            .HasOne(room => room.Hotel)
            .WithMany()
            .HasForeignKey(room => room.HotelId);
        
        modelBuilder.Entity<BookingEntity>()
            .HasOne(booking => booking.Room)
            .WithMany()
            .HasForeignKey(booking => booking.RoomId);
        
        // Indices
        modelBuilder.Entity<BookingEntity>()
            .HasIndex(booking => new { booking.RoomId, booking.Date })
            .IsUnique();
        
        modelBuilder.Entity<RoomEntity>()
            .HasIndex(room => new { room.HotelId, room.Number })
            .IsUnique();
    }
}