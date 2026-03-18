using MeetingRoomBookingSystem.Api.Services;
using MeetingRoomBookingSystem.Api.DTOs;
using MeetingRoomBookingSystem.Api.Data;
using MeetingRoomBookingSystem.Api.Entities;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;

namespace MeetingRoomBookingSystem.Tests;

public class BookingServiceTests
{
    private readonly ApplicationDbContext _context;
    private readonly BookingService _service;

    public BookingServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _context = new ApplicationDbContext(options);
        _context.Rooms.Add(new Room { Id = 1, Name = "Test Room", Capacity = 5, IsActive = true });
        _context.Rooms.Add(new Room { Id = 2, Name = "Other Room", Capacity = 10, IsActive = true });
        _context.SaveChanges();
        
        _service = new BookingService(_context);
    }

    [Fact]
    public async Task CreateBooking_WithValid30MinuteDuration_Succeeds()
    {
        var request = new BookingRequest
        {
            RoomId = 1,
            StartTime = DateTime.UtcNow.AddDays(1),
            DurationMinutes = 30
        };

        var result = await _service.CreateBookingAsync(request);
        result.Should().NotBeNull();
        result.DurationMinutes.Should().Be(30);
    }
    
    [Fact]
    public async Task CreateBooking_WithValid60MinuteDuration_Succeeds()
    {
        var request = new BookingRequest
        {
            RoomId = 1,
            StartTime = DateTime.UtcNow.AddDays(1),
            DurationMinutes = 60
        };

        var result = await _service.CreateBookingAsync(request);
        result.Should().NotBeNull();
        result.DurationMinutes.Should().Be(60);
    }

    [Theory]
    [InlineData(45)] 
    [InlineData(15)] 
    [InlineData(120)]
    public async Task CreateBooking_WithInvalidDuration_ThrowsArgumentException(int durationMinutes)
    {
        var request = new BookingRequest
        {
            RoomId = 1,
            StartTime = DateTime.UtcNow.AddDays(1),
            DurationMinutes = durationMinutes
        };

        Func<Task> act = async () => await _service.CreateBookingAsync(request);
        await act.Should().ThrowAsync<ArgumentException>().WithMessage("*duration must be strictly 30 or 60*");
    }

    [Fact]
    public async Task CreateBooking_WithOverlappingTime_ThrowsConflictException()
    {
        var baseTime = DateTime.UtcNow.AddDays(1);
        await _service.CreateBookingAsync(new BookingRequest { RoomId = 1, StartTime = baseTime, DurationMinutes = 60 });

        var clashingRequest = new BookingRequest {
            RoomId = 1, 
            StartTime = baseTime.AddMinutes(30), 
            DurationMinutes = 60 // Overlaps the last 30 minutes
        };

        Func<Task> act = async () => await _service.CreateBookingAsync(clashingRequest);
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*already booked*");
    }

    [Fact]
    public async Task CreateBooking_SameTimeOtherRoom_Succeeds()
    {
        var baseTime = DateTime.UtcNow.AddDays(1);
        await _service.CreateBookingAsync(new BookingRequest { RoomId = 1, StartTime = baseTime, DurationMinutes = 60 });

        var otherRoomRequest = new BookingRequest {
            RoomId = 2, 
            StartTime = baseTime, 
            DurationMinutes = 60 
        };

        var result = await _service.CreateBookingAsync(otherRoomRequest);
        result.Should().NotBeNull();
    }
    
    [Fact]
    public async Task UpdateBooking_IgnoringSelf_ValidatesCorrectly()
    {
        var baseTime = DateTime.UtcNow.AddDays(2);
        var original = await _service.CreateBookingAsync(new BookingRequest { RoomId = 1, StartTime = baseTime, DurationMinutes = 30 });

        var updateRequest = new BookingRequest { RoomId = 1, StartTime = baseTime, DurationMinutes = 30, OrganizerName = "New Organizer" };

        var result = await _service.UpdateBookingAsync(original.Id, updateRequest);
        result.OrganizerName.Should().Be("New Organizer");
    }

    [Fact]
    public async Task UpdateBooking_CreatingConflict_ThrowsConflictException()
    {
        var baseTime = DateTime.UtcNow.AddDays(3);
        await _service.CreateBookingAsync(new BookingRequest { RoomId = 1, StartTime = baseTime, DurationMinutes = 60 });
        
        var second = await _service.CreateBookingAsync(new BookingRequest { RoomId = 1, StartTime = baseTime.AddMinutes(120), DurationMinutes = 60 });

        var updateToCrash = new BookingRequest { RoomId = 1, StartTime = baseTime.AddMinutes(30), DurationMinutes = 60 };
        Func<Task> act = async () => await _service.UpdateBookingAsync(second.Id, updateToCrash);
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*already booked*");
    }

    [Fact]
    public async Task CancelBooking_Success()
    {
        var baseTime = DateTime.UtcNow.AddDays(4);
        var booking = await _service.CreateBookingAsync(new BookingRequest { RoomId = 1, StartTime = baseTime, DurationMinutes = 30 });

        await _service.CancelBookingAsync(booking.Id);

        var canceled = await _context.Bookings.FindAsync(booking.Id);
        canceled!.Status.Should().Be("Cancelled");
    }
}
