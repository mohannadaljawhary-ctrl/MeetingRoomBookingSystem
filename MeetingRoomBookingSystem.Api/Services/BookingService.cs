using Microsoft.EntityFrameworkCore;
using MeetingRoomBookingSystem.Api.Data;
using MeetingRoomBookingSystem.Api.Entities;
using MeetingRoomBookingSystem.Api.DTOs;

namespace MeetingRoomBookingSystem.Api.Services;

public class BookingService : IBookingService
{
    private readonly ApplicationDbContext _context;

    public BookingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<RoomDto>> GetRoomsAsync()
    {
        return await _context.Rooms
            .Select(r => new RoomDto
            {
                Id = r.Id,
                Name = r.Name,
                Capacity = r.Capacity,
                Location = r.Location,
                IsActive = r.IsActive
            }).ToListAsync();
    }

    public async Task<List<RoomDto>> GetRoomsStatusAsync(DateTime atTime)
    {
        var rooms = await _context.Rooms
            .Include(r => r.Bookings)
            .ToListAsync();

        return rooms.Select(r => new RoomDto
        {
            Id = r.Id,
            Name = r.Name,
            Capacity = r.Capacity,
            Location = r.Location,
            IsActive = r.IsActive,
            CurrentStatus = r.Bookings.Any(b => b.Status == "Active" && b.StartTime <= atTime && b.EndTime > atTime) 
                ? "Booked" : "Available"
        }).ToList();
    }

    public async Task<BookingResponse> GetBookingAsync(int id)
    {
        var booking = await _context.Bookings
            .Include(b => b.Room)
            .Include(b => b.Invitees)
            .FirstOrDefaultAsync(b => b.Id == id)
            ?? throw new KeyNotFoundException($"Booking with ID {id} not found.");

        return MapToResponse(booking);
    }

    public async Task<BookingResponse> CreateBookingAsync(BookingRequest request)
    {
        await ValidateBookingRulesAsync(request);

        var booking = new Booking
        {
            RoomId = request.RoomId,
            Title = request.Title,
            OrganizerName = request.OrganizerName,
            StartTime = request.StartTime,
            EndTime = request.StartTime.AddMinutes(request.DurationMinutes),
            DurationMinutes = request.DurationMinutes,
            Status = "Active",
            CreatedAt = DateTime.UtcNow,
            Invitees = request.Invitees.Select(i => new BookingInvitee { NameOrEmail = i }).ToList()
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        // Load room name for response
        booking.Room = await _context.Rooms.FirstAsync(r => r.Id == booking.RoomId);

        return MapToResponse(booking);
    }

    public async Task<BookingResponse> UpdateBookingAsync(int id, BookingRequest request)
    {
        var booking = await _context.Bookings
            .Include(b => b.Invitees)
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.Id == id)
            ?? throw new KeyNotFoundException($"Booking with ID {id} not found.");

        if (booking.Status == "Cancelled")
            throw new InvalidOperationException("Cannot update a cancelled booking.");

        await ValidateBookingRulesAsync(request, id);

        booking.RoomId = request.RoomId;
        booking.Title = request.Title;
        booking.OrganizerName = request.OrganizerName;
        booking.StartTime = request.StartTime;
        booking.DurationMinutes = request.DurationMinutes;
        booking.EndTime = request.StartTime.AddMinutes(request.DurationMinutes);
        booking.UpdatedAt = DateTime.UtcNow;

        _context.BookingInvitees.RemoveRange(booking.Invitees);
        booking.Invitees = request.Invitees.Select(i => new BookingInvitee { NameOrEmail = i }).ToList();

        await _context.SaveChangesAsync();
        
        booking.Room = await _context.Rooms.FirstAsync(r => r.Id == booking.RoomId);

        return MapToResponse(booking);
    }

    public async Task CancelBookingAsync(int id)
    {
        var booking = await _context.Bookings.FindAsync(id)
            ?? throw new KeyNotFoundException($"Booking with ID {id} not found.");

        // Implementing status-based cancellation to retain audit history
        if (booking.Status == "Cancelled")
            throw new InvalidOperationException("Booking is already cancelled.");

        booking.Status = "Cancelled";
        booking.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
    }

    private async Task ValidateBookingRulesAsync(BookingRequest request, int? excludeId = null)
    {
        // 1. Validate Duration
        if (request.DurationMinutes != 30 && request.DurationMinutes != 60)
            throw new ArgumentException("Booking duration must be strictly 30 or 60 minutes.");

        var proposedEndTime = request.StartTime.AddMinutes(request.DurationMinutes);

        // 2. Validate Room Exists and is Active
        var room = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == request.RoomId);
        if (room == null)
            throw new KeyNotFoundException($"Room {request.RoomId} does not exist.");
            
        if (!room.IsActive)
            throw new InvalidOperationException($"Room {room.Name} is currently inactive and cannot be booked.");

        // 3. Detect Overlaps (Conflict validation rule)
        // newStart < existingEnd AND newEnd > existingStart
        bool isConflict = await _context.Bookings.AnyAsync(b =>
            b.RoomId == request.RoomId &&
            b.Status == "Active" &&
            b.Id != excludeId &&
            request.StartTime < b.EndTime &&
            proposedEndTime > b.StartTime); 

        if (isConflict)
            throw new InvalidOperationException("The room is already booked during this time period.");
    }

    private static BookingResponse MapToResponse(Booking b) => new BookingResponse
    {
        Id = b.Id,
        RoomId = b.RoomId,
        RoomName = b.Room?.Name ?? string.Empty,
        Title = b.Title,
        OrganizerName = b.OrganizerName,
        StartTime = b.StartTime,
        EndTime = b.EndTime,
        DurationMinutes = b.DurationMinutes,
        Status = b.Status,
        Invitees = b.Invitees?.Select(i => i.NameOrEmail).ToList() ?? new List<string>()
    };
}
