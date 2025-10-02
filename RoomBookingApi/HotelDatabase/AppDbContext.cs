using HotelDatabase.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelDatabase;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<HotelEntity> Hotels { get; set; }
    public DbSet<RoomBookingSlotEntity> Bookings { get; set; }
    public DbSet<RoomEntity> Rooms { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Keys
        modelBuilder.Entity<HotelEntity>()
            .HasKey(hotel => hotel.Id);

        modelBuilder.Entity<RoomEntity>()
            .HasKey(room => room.Id);

        modelBuilder.Entity<RoomBookingSlotEntity>()
            .HasKey(booking => booking.Id);
        
        // Relationships
        modelBuilder.Entity<RoomEntity>()
            .HasOne(room => room.Hotel)
            .WithMany()
            .HasForeignKey(room => room.HotelId);
        
        modelBuilder.Entity<RoomBookingSlotEntity>()
            .HasOne(booking => booking.Room)
            .WithMany()
            .HasForeignKey(booking => booking.RoomId);
        
        // todo - consider if these required
        
        // Indices
        modelBuilder.Entity<RoomBookingSlotEntity>()
            .HasIndex(booking => new { booking.RoomId, booking.Date })
            .IsUnique();
        
        modelBuilder.Entity<RoomEntity>()
            .HasIndex(room => new { room.HotelId, room.Number })
            .IsUnique();
    }
}