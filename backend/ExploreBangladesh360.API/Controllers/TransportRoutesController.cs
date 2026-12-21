using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs.TourPlanner;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.API.Controllers;

[ApiController]
[Route("api/transportroutes")]
public class TransportRoutesController : ControllerBase
{
    private readonly ITransportRouteService _service;

    public TransportRoutesController(
        ITransportRouteService service)
    {
        _service = service;
    }

    // Get all active transport routes
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        [FromQuery] TransportRouteFilterDTO filter)
    {
        try
        {
            var routes = await _service.GetAllAsync(filter);

            return Ok(routes);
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

    // Get transport route by ID
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var route = await _service.GetByIdAsync(id);

        if (route == null)
            return NotFound(new
            {
                message = "Transport route not found."
            });

        return Ok(route);
    }

    // Create transport route
    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Create(
        CreateTransportRouteDTO dto)
    {
        try
        {
            var route = await _service.CreateAsync(dto);

            if (route.IsActive)
            {
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = route.Id },
                    route);
            }

            return StatusCode(201, route);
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

    // Update transport route
    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Update(
        int id,
        UpdateTransportRouteDTO dto)
    {
        try
        {
            var route = await _service.UpdateAsync(id, dto);

            if (route == null)
                return NotFound(new
                {
                    message = "Transport route not found."
                });

            return Ok(route);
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

    // Delete or deactivate transport route
    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound(new
                {
                    message = "Transport route not found."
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

    private static bool IsConstraintConflict(
        DbUpdateException ex)
    {
        return ex.InnerException is SqlException
        {
            Number: 2601 or 2627 or 547
        };
    }
}