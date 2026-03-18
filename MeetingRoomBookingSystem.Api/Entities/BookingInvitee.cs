namespace MeetingRoomBookingSystem.Api.Entities;

public class BookingInvitee
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;
    public string NameOrEmail { get; set; } = string.Empty;
}
