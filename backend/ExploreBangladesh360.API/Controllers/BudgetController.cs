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
[Route("api/budget")]
[Authorize(Roles = AppRoles.Tourist)]
public class BudgetController : ControllerBase
{
    private readonly IBudgetService _service;

    public BudgetController(IBudgetService service)
    {
        _service = service;
    }

    // Create budget item
    [HttpPost("/api/tourplans/{tourPlanId:int}/budget")]
    public async Task<IActionResult> Create(
        int tourPlanId,
        CreateBudgetItemDTO dto)
    {
        var userId = GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var item = await _service.CreateAsync(
                tourPlanId, userId, dto);

            if (item == null)
                return NotFound(new
                {
                    message = "Tour plan not found."
                });

            return StatusCode(201, item);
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

    // Get all budget items
    [HttpGet("/api/tourplans/{tourPlanId:int}/budget")]
    public async Task<IActionResult> GetAll(int tourPlanId)
    {
        var userId = GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var items = await _service.GetAllAsync(
            tourPlanId, userId);

        if (items == null)
            return NotFound(new
            {
                message = "Tour plan not found."
            });

        return Ok(items);
    }

    // Get budget summary
    [HttpGet("/api/tourplans/{tourPlanId:int}/budget/summary")]
    public async Task<IActionResult> GetSummary(int tourPlanId)
    {
        var userId = GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var summary = await _service.GetSummaryAsync(
            tourPlanId, userId);

        if (summary == null)
            return NotFound(new
            {
                message = "Tour plan not found."
            });

        return Ok(summary);
    }

    // Update budget item
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateBudgetItemDTO dto)
    {
        var userId = GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var item = await _service.UpdateAsync(
                id, userId, dto);

            if (item == null)
                return NotFound(new
                {
                    message = "Budget item not found."
                });

            return Ok(item);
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

    // Delete budget item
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
                    message = "Budget item not found."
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