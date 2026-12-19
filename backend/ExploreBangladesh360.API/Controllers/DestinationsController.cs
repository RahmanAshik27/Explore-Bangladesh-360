using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.API.Controllers;

[ApiController]
[Route("api/destinations")]
public class DestinationsController : ControllerBase
{
    private readonly IDestinationService _service;

    public DestinationsController(IDestinationService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        [FromQuery] DestinationFilterDTO filter)
    {
        var destinations = await _service.GetAllAsync(filter);

        return Ok(destinations);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var destination = await _service.GetByIdAsync(id);

        if (destination == null)
            return NotFound(new { message = "Destination not found." });

        return Ok(destination);
    }

    [HttpGet("admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> GetAllForAdmin(
        [FromQuery] DestinationFilterDTO filter)
    {
        var destinations = await _service.GetAllAsync(filter, true);

        return Ok(destinations);
    }

    [HttpGet("admin/{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> GetAdminById(int id)
    {
        var destination = await _service.GetByIdAsync(id, true);

        if (destination == null)
            return NotFound(new { message = "Destination not found." });

        return Ok(destination);
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Create(DestinationRequestDTO dto)
    {
        try
        {
            var destination = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetAdminById),
                new { id = destination.Id },
                destination);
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

    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Update(
        int id, DestinationRequestDTO dto)
    {
        try
        {
            var destination = await _service.UpdateAsync(id, dto);

            if (destination == null)
                return NotFound(new { message = "Destination not found." });

            return Ok(destination);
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

    [HttpPatch("{id:int}/publish")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Publish(int id)
    {
        return await ChangePublicationAsync(id, true);
    }

    [HttpPatch("{id:int}/unpublish")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Unpublish(int id)
    {
        return await ChangePublicationAsync(id, false);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Destination not found." });

            return NoContent();
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (DbUpdateException ex) when (IsConstraintConflict(ex))
        {
            return Conflict(new { message = "Related data exists." });
        }
    }

    private async Task<IActionResult> ChangePublicationAsync(
        int id, bool isPublished)
    {
        try
        {
            var destination = await _service.SetPublishedAsync(
                id, isPublished);

            if (destination == null)
                return NotFound(new { message = "Destination not found." });

            return Ok(destination);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (DbUpdateException ex) when (IsConstraintConflict(ex))
        {
            return Conflict(new { message = "Data conflict." });
        }
    }

    private static bool IsConstraintConflict(DbUpdateException ex)
    {
        return ex.InnerException is SqlException
        {
            Number: 2601 or 2627 or 547
        };
    }
}