using Microsoft.AspNetCore.Mvc;
using MeetingRoomBookingSystem.Api.DTOs;
using MeetingRoomBookingSystem.Api.Services;

namespace MeetingRoomBookingSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public RoomsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomDto>>> GetRooms()
    {
        var rooms = await _bookingService.GetRoomsAsync();
        return Ok(rooms);
    }

    [HttpGet("status")]
    public async Task<ActionResult<IEnumerable<RoomDto>>> GetRoomsStatus([FromQuery] DateTime? atTime)
    {
        var timeToCheck = atTime ?? DateTime.UtcNow;
        var statuses = await _bookingService.GetRoomsStatusAsync(timeToCheck);
        return Ok(statuses);
    }
}
