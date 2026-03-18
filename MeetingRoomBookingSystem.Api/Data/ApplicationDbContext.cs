using Microsoft.EntityFrameworkCore;
using MeetingRoomBookingSystem.Api.Entities;

namespace MeetingRoomBookingSystem.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Room> Rooms { get; set; } = null!;
    public DbSet<Booking> Bookings { get; set; } = null!;
    public DbSet<BookingInvitee> BookingInvitees { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Room)
            .WithMany(r => r.Bookings)
            .HasForeignKey(b => b.RoomId);

        modelBuilder.Entity<BookingInvitee>()
            .HasOne(bi => bi.Booking)
            .WithMany(b => b.Invitees)
            .HasForeignKey(bi => bi.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Room>().HasData(
            new Room { Id = 1, Name = "Alpha Conference", Capacity = 10, Location = "Floor 1", IsActive = true },
            new Room { Id = 2, Name = "Beta Huddle", Capacity = 4, Location = "Floor 2", IsActive = true },
            new Room { Id = 3, Name = "Gamma Boardroom", Capacity = 20, Location = "Floor 3", IsActive = true }
        );
    }
}
