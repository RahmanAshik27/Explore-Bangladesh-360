using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ExploreBangladesh360.API.Controllers;

[ApiController]
[Route("api/divisions")]
public class DivisionsController : ControllerBase
{
    private readonly IDivisionService _service;

    public DivisionsController(IDivisionService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var divisions = await _service.GetAllAsync();

        return Ok(divisions);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var division = await _service.GetByIdAsync(id);

        if (division == null)
            return NotFound(new { message = "Division not found." });

        return Ok(division);
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Create(DivisionRequestDTO dto)
    {
        try
        {
            var division = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = division.Id },
                division);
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
        int id, DivisionRequestDTO dto)
    {
        try
        {
            var division = await _service.UpdateAsync(id, dto);

            if (division == null)
                return NotFound(new { message = "Division not found." });

            return Ok(division);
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
                return NotFound(new { message = "Division not found." });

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