using MeetingRoomBookingSystem.Api.DTOs;

namespace MeetingRoomBookingSystem.Api.Services;

public interface IBookingService
{
    Task<List<RoomDto>> GetRoomsAsync();
    Task<List<RoomDto>> GetRoomsStatusAsync(DateTime atTime);
    Task<BookingResponse> GetBookingAsync(int id);
    Task<BookingResponse> CreateBookingAsync(BookingRequest request);
    Task<BookingResponse> UpdateBookingAsync(int id, BookingRequest request);
    Task CancelBookingAsync(int id);
}
