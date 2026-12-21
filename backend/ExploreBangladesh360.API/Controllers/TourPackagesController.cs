using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreBangladesh360.API.Controllers;

[ApiController]
[Route("api/tourpackages")]
public class TourPackagesController
    : CompanyMarketplaceControllerBase
{
    private readonly ITourPackageService _service;

    public TourPackagesController(ITourPackageService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public Task<IActionResult> GetAll(
        [FromQuery] TourPackageFilterDTO filter)
        => RespondAsync(() => _service.GetAllAsync(filter));

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public Task<IActionResult> GetById(int id)
        => RespondAsync(() => _service.GetByIdAsync(id));

    [HttpGet("me")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> GetMine(
        [FromQuery] TourPackageFilterDTO filter)
        => RespondAsync(
            () => _service.GetMineAsync(CurrentUserId, filter));

    [HttpPost]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Create(CreateTourPackageDTO dto)
        => RespondAsync(
            () => _service.CreateAsync(CurrentUserId, dto), 201);

    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Update(
        int id, UpdateTourPackageDTO dto)
        => RespondAsync(
            () => _service.UpdateAsync(id, CurrentUserId, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Delete(int id)
        => DeleteResponseAsync(
            () => _service.DeleteAsync(id, CurrentUserId));

    [HttpPut("{id:int}/publish")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Publish(int id)
        => RespondAsync(
            () => _service.SetPublishedAsync(
                id, CurrentUserId, true));

    [HttpPut("{id:int}/unpublish")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Unpublish(int id)
        => RespondAsync(
            () => _service.SetPublishedAsync(
                id, CurrentUserId, false));
}
