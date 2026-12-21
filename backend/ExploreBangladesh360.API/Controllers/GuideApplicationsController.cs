
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExploreBangladesh360.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class GuideApplicationsController : ControllerBase
{
    private readonly IGuideApplicationService _guideService;

    public GuideApplicationsController(
        IGuideApplicationService guideService)
    {
        _guideService = guideService;
    }

    // POST: api/GuideApplications
    // Logged-in user applies to become a guide
    [HttpPost]
    public async Task<IActionResult> Apply(
        [FromBody] CreateGuideApplicationDTO dto)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _guideService.ApplyAsync(
                userId, dto);

            return StatusCode(201, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // GET: api/GuideApplications/me
    // Logged-in user sees their applications
    [HttpGet("me")]
    public async Task<IActionResult> GetMyApplications()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await _guideService
            .GetMyApplicationsAsync(userId);

        return Ok(result);
    }

    // GET: api/GuideApplications?status=1
    // Only Admin can view all applications
    [HttpGet]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> GetAll(
        [FromQuery] VerificationStatus? status)
    {
        if (status.HasValue &&
            !Enum.IsDefined(status.Value))
        {
            return BadRequest(new
            {
                message = "Invalid application status."
            });
        }

        var result = await _guideService.GetAllAsync(status);

        return Ok(result);
    }

    // PUT: api/GuideApplications/1/approve
    // Only Admin can approve applications
    [HttpPut("{id:int}/approve")]
    [Authorize(Roles = AppRoles.Admin)]
    public Task<IActionResult> Approve(
        int id,
        [FromBody] ReviewGuideApplicationDTO dto)
    {
        return ReviewAsync(id, dto, approve: true);
    }

    // PUT: api/GuideApplications/1/reject
    // Only Admin can reject applications
    [HttpPut("{id:int}/reject")]
    [Authorize(Roles = AppRoles.Admin)]
    public Task<IActionResult> Reject(
        int id,
        [FromBody] ReviewGuideApplicationDTO dto)
    {
        return ReviewAsync(id, dto, approve: false);
    }

    // Shared handling for Admin review actions
    private async Task<IActionResult> ReviewAsync(
        int id,
        ReviewGuideApplicationDTO dto,
        bool approve)
    {
        var adminUserId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(adminUserId))
            return Unauthorized();

        try
        {
            var result = approve
                ? await _guideService.ApproveAsync(
                    id, adminUserId, dto)
                : await _guideService.RejectAsync(
                    id, adminUserId, dto);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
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
