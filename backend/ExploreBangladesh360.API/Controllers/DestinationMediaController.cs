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
[Route("api/destinations/{destinationId:int}/media")]
public class DestinationMediaController : ControllerBase
{
    private readonly IDestinationMediaService _service;

    public DestinationMediaController(
        IDestinationMediaService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(int destinationId)
    {
        var media = await _service.GetAllAsync(destinationId);

        if (media == null)
            return NotFound(new { message = "Destination not found." });

        return Ok(media);
    }

    [HttpGet("{mediaId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(
        int destinationId, int mediaId)
    {
        var media = await _service.GetByIdAsync(
            destinationId, mediaId);

        if (media == null)
            return NotFound(new { message = "Media not found." });

        return Ok(media);
    }

    [HttpGet("admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> GetAllForAdmin(
        int destinationId)
    {
        var media = await _service.GetAllAsync(
            destinationId, true);

        if (media == null)
            return NotFound(new { message = "Destination not found." });

        return Ok(media);
    }

    [HttpGet("admin/{mediaId:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> GetAdminById(
        int destinationId, int mediaId)
    {
        var media = await _service.GetByIdAsync(
            destinationId, mediaId, true);

        if (media == null)
            return NotFound(new { message = "Media not found." });

        return Ok(media);
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Create(
        int destinationId, DestinationMediaRequestDTO dto)
    {
        try
        {
            var media = await _service.CreateAsync(
                destinationId, dto);

            if (media == null)
                return NotFound(new { message = "Destination not found." });

            return CreatedAtAction(
                nameof(GetAdminById),
                new
                {
                    destinationId,
                    mediaId = media.Id
                },
                media);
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
            return Conflict(new { message = "Media data conflict." });
        }
    }

    [HttpPut("{mediaId:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Update(
        int destinationId,
        int mediaId,
        DestinationMediaRequestDTO dto)
    {
        try
        {
            var media = await _service.UpdateAsync(
                destinationId, mediaId, dto);

            if (media == null)
                return NotFound(new { message = "Media not found." });

            return Ok(media);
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
            return Conflict(new { message = "Media data conflict." });
        }
    }

    [HttpDelete("{mediaId:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(
        int destinationId, int mediaId)
    {
        try
        {
            var deleted = await _service.DeleteAsync(
                destinationId, mediaId);

            if (!deleted)
                return NotFound(new { message = "Media not found." });

            return NoContent();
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