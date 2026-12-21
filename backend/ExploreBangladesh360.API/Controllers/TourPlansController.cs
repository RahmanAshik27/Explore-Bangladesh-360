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
[Route("api/tourplans")]
[Authorize(Roles = AppRoles.Tourist)]
public class TourPlansController : ControllerBase
{
    private readonly ITourPlanService _service;

    public TourPlansController(ITourPlanService service)
    {
        _service = service;
    }

    // Create tour plan
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateTourPlanDTO dto)
    {
        var userId = GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var plan = await _service.CreateAsync(userId, dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = plan.Id },
                plan);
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

    // Get current user's tour plans
    [HttpGet("me")]
    public async Task<IActionResult> GetMyPlans(
        [FromQuery] TourPlanFilterDTO filter)
    {
        var userId = GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var plans = await _service.GetAllAsync(
                userId, filter);

            return Ok(plans);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Get tour plan by ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var plan = await _service.GetByIdAsync(id, userId);

        if (plan == null)
            return NotFound(new
            {
                message = "Tour plan not found."
            });

        return Ok(plan);
    }

    // Update tour plan
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, UpdateTourPlanDTO dto)
    {
        var userId = GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var plan = await _service.UpdateAsync(
                id, userId, dto);

            if (plan == null)
                return NotFound(new
                {
                    message = "Tour plan not found."
                });

            return Ok(plan);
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

    // Delete tour plan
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
                    message = "Tour plan not found."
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

    // Change tour plan status
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id, UpdateTourPlanStatusDTO dto)
    {
        var userId = GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var plan = await _service.UpdateStatusAsync(
                id, userId, dto.Status);

            if (plan == null)
                return NotFound(new
                {
                    message = "Tour plan not found."
                });

            return Ok(plan);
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