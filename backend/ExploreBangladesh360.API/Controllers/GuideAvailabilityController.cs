
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExploreBangladesh360.API.Controllers;

[Route("api/guideavailability")]
[ApiController]
public class GuideAvailabilityController : ControllerBase
{
    private readonly IGuideAvailabilityService _availabilityService;

    public GuideAvailabilityController(
        IGuideAvailabilityService availabilityService)
    {
        _availabilityService = availabilityService;
    }

    // GET: api/guides/1/availability
    // Public: View a published guide's availability
    [HttpGet("/api/guides/{guideProfileId:int}/availability")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByGuideId(
        int guideProfileId)
    {
        try
        {
            var result = await _availabilityService
                .GetByGuideIdAsync(guideProfileId);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // GET: api/guideavailability/me
    // Approved guide views their own availability
    [HttpGet("me")]
    [Authorize(Roles = AppRoles.Guide)]
    public async Task<IActionResult> GetMyAvailability()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _availabilityService
                .GetMyAvailabilityAsync(userId);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // PUT: api/guideavailability
    // Approved guide creates or updates availability
    [HttpPut]
    [Authorize(Roles = AppRoles.Guide)]
    public async Task<IActionResult> SetMyAvailability(
        [FromBody] UpdateGuideAvailabilityDTO dto)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _availabilityService
                .SetMyAvailabilityAsync(userId, dto);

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
