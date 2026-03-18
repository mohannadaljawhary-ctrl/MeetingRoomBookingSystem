using Microsoft.AspNetCore.Mvc;
using MeetingRoomBookingSystem.Api.DTOs;
using MeetingRoomBookingSystem.Api.Services;

namespace MeetingRoomBookingSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<BookingResponse>> GetBooking(int id)
    {
        var result = await _bookingService.GetBookingAsync(id);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<BookingResponse>> CreateBooking([FromBody] BookingRequest request)
    {
        var result = await _bookingService.CreateBookingAsync(request);
        return CreatedAtAction(nameof(GetBooking), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BookingResponse>> UpdateBooking(int id, [FromBody] BookingRequest request)
    {
        var result = await _bookingService.UpdateBookingAsync(id, request);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        await _bookingService.CancelBookingAsync(id);
        return NoContent();
    }
}
