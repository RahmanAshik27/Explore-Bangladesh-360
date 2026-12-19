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
[Route("api/destination-categories")]
public class DestinationCategoriesController : ControllerBase
{
    private readonly IDestinationCategoryService _service;

    public DestinationCategoriesController(
        IDestinationCategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _service.GetAllAsync();

        return Ok(categories);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _service.GetByIdAsync(id);

        if (category == null)
            return NotFound(new { message = "Category not found." });

        return Ok(category);
    }

    [HttpGet("admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> GetAllForAdmin()
    {
        var categories = await _service.GetAllAsync(true);

        return Ok(categories);
    }

    [HttpGet("admin/{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> GetAdminById(int id)
    {
        var category = await _service.GetByIdAsync(id, true);

        if (category == null)
            return NotFound(new { message = "Category not found." });

        return Ok(category);
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Create(
        DestinationCategoryRequestDTO dto)
    {
        try
        {
            var category = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetAdminById),
                new { id = category.Id },
                category);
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
        int id, DestinationCategoryRequestDTO dto)
    {
        try
        {
            var category = await _service.UpdateAsync(id, dto);

            if (category == null)
                return NotFound(new { message = "Category not found." });

            return Ok(category);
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
                return NotFound(new { message = "Category not found." });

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