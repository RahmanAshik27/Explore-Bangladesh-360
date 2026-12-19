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
[Route("api/districts")]
public class DistrictsController : ControllerBase
{
    private readonly IDistrictService _service;

    public DistrictsController(IDistrictService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        [FromQuery, Range(1, int.MaxValue)] int? divisionId)
    {
        var districts = await _service.GetAllAsync(divisionId);

        return Ok(districts);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var district = await _service.GetByIdAsync(id);

        if (district == null)
            return NotFound(new { message = "District not found." });

        return Ok(district);
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Create(DistrictRequestDTO dto)
    {
        try
        {
            var district = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = district.Id },
                district);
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
        int id, DistrictRequestDTO dto)
    {
        try
        {
            var district = await _service.UpdateAsync(id, dto);

            if (district == null)
                return NotFound(new { message = "District not found." });

            return Ok(district);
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

    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "District not found." });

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

    private static bool IsConstraintConflict(DbUpdateException ex)
    {
        return ex.InnerException is SqlException
        {
            Number: 2601 or 2627 or 547
        };
    }
}