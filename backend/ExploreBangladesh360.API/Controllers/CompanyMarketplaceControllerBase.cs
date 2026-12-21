using ExploreBangladesh360.BLL.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace ExploreBangladesh360.API.Controllers;

public abstract class CompanyMarketplaceControllerBase
    : ControllerBase
{
    protected string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException();

    protected Task<IActionResult> RespondAsync<T>(
        Func<Task<T>> action, int statusCode = 200)
    {
        return ExecuteAsync(async () =>
            StatusCode(statusCode, await action()));
    }

    protected Task<IActionResult> DeleteResponseAsync(
        Func<Task> action)
    {
        return ExecuteAsync(async () =>
        {
            await action();
            return NoContent();
        });
    }

    private async Task<IActionResult> ExecuteAsync(
        Func<Task<IActionResult>> action)
    {
        try
        {
            return await action();
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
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
            if (User.Identity?.IsAuthenticated != true)
                return Unauthorized();

            return StatusCode(403, new
            {
                message = "Permission denied."
            });
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new
            {
                message = "Concurrent modification detected. Please retry."
            });
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sql
                && IsConflict(sql.Number))
        {
            return Conflict(new
            {
                message = "Database conflict. Please retry."
            });
        }
        catch (SqlException ex)
            when (IsConflict(ex.Number))
        {
            return Conflict(new
            {
                message = "Database conflict. Please retry."
            });
        }
    }

    private static bool IsConflict(int number)
    {
        return number is 2601 or 2627 or 547 or 1205 or 1222;
    }
}
