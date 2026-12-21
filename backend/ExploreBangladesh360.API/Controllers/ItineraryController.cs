using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs.TourPlanner;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace ExploreBangladesh360.API.Controllers;

[ApiController]
[Route("api/itinerary")]
[Authorize(Roles = AppRoles.Tourist)]
public class ItineraryController : ControllerBase
{
    private readonly IItineraryService _service;

    public ItineraryController(IItineraryService service)
    {
        _service = service;
    }

    // Create itinerary activity
    [HttpPost("/api/tourplans/{tourPlanId:int}/activities")]
    public async Task<IActionResult> Create(
        int tourPlanId,
        CreateItineraryActivityDTO dto)
    {
        var userId = GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var activity = await _service.CreateAsync(
                tourPlanId, userId, dto);

            if (activity == null)
                return NotFound(new
                {
                    message = "Tour plan not found."
                });

            return StatusCode(201, activity);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (DbUpdateException ex) when (IsConstraintConflict(ex))
        {
            return Conflict(new { message = "Data conflict." });
        }
    }

    // Get all activities of a tour plan
    [HttpGet("/api/tourplans/{tourPlanId:int}/activities")]
    public async Task<IActionResult> GetAll(int tourPlanId)
    {
        var userId = GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var activities = await _service.GetAllAsync(
            tourPlanId, userId);

        if (activities == null)
            return NotFound(new
            {
                message = "Tour plan not found."
            });

        return Ok(activities);
    }

    // Update itinerary activity
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateItineraryActivityDTO dto)
    {
        var userId = GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var activity = await _service.UpdateAsync(
                id, userId, dto);

            if (activity == null)
                return NotFound(new
                {
                    message = "Activity not found."
                });

            return Ok(activity);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (DbUpdateException ex) when (IsConstraintConflict(ex))
        {
            return Conflict(new { message = "Data conflict." });
        }
    }

    // Delete itinerary activity
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var deleted = await _service.DeleteAsync(
                id, userId);

            if (!deleted)
                return NotFound(new
                {
                    message = "Activity not found."
                });

            return NoContent();
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (DbUpdateException ex) when (IsConstraintConflict(ex))
        {
            return Conflict(new
            {
                message = "Related data exists."
            });
        }
    }

    // Change activity completion status
    [HttpPut("{id:int}/complete")]
    public async Task<IActionResult> SetCompletion(
        int id,
        UpdateItineraryCompletionDTO dto)
    {
        var userId = GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        if (!dto.IsCompleted.HasValue)
            return BadRequest(new
            {
                message = "Completion status is required."
            });

        try
        {
            var activity = await _service.SetCompletionAsync(
                id, userId, dto.IsCompleted.Value);

            if (activity == null)
                return NotFound(new
                {
                    message = "Activity not found."
                });

            return Ok(activity);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (DbUpdateException ex) when (IsConstraintConflict(ex))
        {
            return Conflict(new { message = "Data conflict." });
        }
    }

    private string? GetUserId()
    {
        return User.FindFirstValue(
            ClaimTypes.NameIdentifier);
    }

    private static bool IsConstraintConflict(
        DbUpdateException ex)
    {
        return ex.InnerException is SqlException
        {
            Number: 2601 or 2627 or 547
        };
    }
}