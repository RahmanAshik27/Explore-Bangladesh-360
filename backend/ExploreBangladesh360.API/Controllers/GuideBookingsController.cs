
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExploreBangladesh360.API.Controllers;

[Route("api/guidebookings")]
[ApiController]
[Authorize]
public class GuideBookingsController : ControllerBase
{
    private readonly IGuideBookingService _bookingService;

    public GuideBookingsController(
        IGuideBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    // POST: api/guidebookings
    // Tourist creates a booking request
    [HttpPost]
    [Authorize(Roles = AppRoles.Tourist)]
    public async Task<IActionResult> Create(
        [FromBody] CreateGuideBookingDTO dto)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _bookingService.CreateAsync(
                userId, dto);

            return StatusCode(201, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // GET: api/guidebookings/me
    // Tourist or guide views their own bookings
    [HttpGet("me")]
    public async Task<IActionResult> GetMyBookings()
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _bookingService
                .GetMyBookingsAsync(userId);

            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // PUT: api/guidebookings/1/confirm
    // Guide confirms a pending booking
    [HttpPut("{id:int}/confirm")]
    [Authorize(Roles = AppRoles.Guide)]
    public Task<IActionResult> Confirm(int id)
    {
        return ExecuteBookingActionAsync(
            id, _bookingService.ConfirmAsync);
    }

    // PUT: api/guidebookings/1/reject
    // Guide rejects a pending booking
    [HttpPut("{id:int}/reject")]
    [Authorize(Roles = AppRoles.Guide)]
    public Task<IActionResult> Reject(int id)
    {
        return ExecuteBookingActionAsync(
            id, _bookingService.RejectAsync);
    }

    // PUT: api/guidebookings/1/cancel
    // Tourist or assigned guide cancels a booking
    [HttpPut("{id:int}/cancel")]
    public Task<IActionResult> Cancel(int id)
    {
        return ExecuteBookingActionAsync(
            id, _bookingService.CancelAsync);
    }

    // PUT: api/guidebookings/1/complete
    // Guide completes a confirmed booking
    [HttpPut("{id:int}/complete")]
    [Authorize(Roles = AppRoles.Guide)]
    public Task<IActionResult> Complete(int id)
    {
        return ExecuteBookingActionAsync(
            id, _bookingService.CompleteAsync);
    }

    // Get the logged-in user's ID from JWT
    private string? GetCurrentUserId()
    {
        return User.FindFirstValue(
            ClaimTypes.NameIdentifier);
    }

    // Shared handling for booking status changes
    private async Task<IActionResult> ExecuteBookingActionAsync(
        int bookingId,
        Func<int, string, Task<GuideBookingResponseDTO>> action)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await action(bookingId, userId);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
