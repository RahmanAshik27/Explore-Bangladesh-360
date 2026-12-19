
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExploreBangladesh360.API.Controllers;

[Route("api/guides")]
[ApiController]
public class GuidesController : ControllerBase
{
    private readonly IGuideProfileService _guideService;

    public GuidesController(
        IGuideProfileService guideService)
    {
        _guideService = guideService;
    }

    // GET: api/guides
    // Public guide search with filtering and pagination
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Search(
        [FromQuery] GuideSearchRequestDTO request)
    {
        try
        {
            var result = await _guideService.SearchAsync(request);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/guides/me
    // Logged-in guide views own profile
    [HttpGet("me")]
    [Authorize(Roles = AppRoles.Guide)]
    public async Task<IActionResult> GetMyProfile()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var profile = await _guideService
                .GetMyProfileAsync(userId);

            if (profile == null)
            {
                return NotFound(new
                {
                    message = "Guide profile not found."
                });
            }

            return Ok(profile);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // GET: api/guides/1
    // Public guide details
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var profile = await _guideService.GetByIdAsync(id);

        if (profile == null)
        {
            return NotFound(new
            {
                message = "Guide not found."
            });
        }

        return Ok(profile);
    }

    // PUT: api/guides/me
    // Approved guide updates own profile
    [HttpPut("me")]
    [Authorize(Roles = AppRoles.Guide)]
    public async Task<IActionResult> UpdateMyProfile(
        [FromBody] UpdateGuideProfileDTO dto)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _guideService
                .UpdateMyProfileAsync(userId, dto);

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
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }



    // PUT: api/guides/me/publish
    // Approved guide publishes their completed profile
    [HttpPut("me/publish")]
    [Authorize(Roles = AppRoles.Guide)]
    public async Task<IActionResult> PublishMyProfile()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _guideService
                .PublishMyProfileAsync(userId);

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
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

}
