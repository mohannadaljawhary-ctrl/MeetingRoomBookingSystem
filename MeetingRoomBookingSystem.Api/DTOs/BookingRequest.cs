namespace MeetingRoomBookingSystem.Api.DTOs;

public class BookingRequest
{
    public int RoomId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string OrganizerName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public int DurationMinutes { get; set; } // 30 or 60
    public List<string> Invitees { get; set; } = new List<string>();
}
