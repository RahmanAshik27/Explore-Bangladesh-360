using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreBangladesh360.API.Controllers;

[ApiController]
[Route("api/packageitineraries")]
public class PackageItinerariesController
    : CompanyMarketplaceControllerBase
{
    private readonly IPackageItineraryService _service;

    public PackageItinerariesController(
        IPackageItineraryService service)
    {
        _service = service;
    }

    [HttpGet("/api/tourpackages/{packageId:int}/itinerary")]
    [AllowAnonymous]
    public Task<IActionResult> GetAll(int packageId)
        => RespondAsync(
            () => _service.GetAllAsync(packageId));

    [HttpPost("/api/tourpackages/{packageId:int}/itinerary")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Create(
        int packageId, CreatePackageItineraryDTO dto)
        => RespondAsync(
            () => _service.CreateAsync(
                packageId, CurrentUserId, dto), 201);

    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Update(
        int id, UpdatePackageItineraryDTO dto)
        => RespondAsync(
            () => _service.UpdateAsync(id, CurrentUserId, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Delete(int id)
        => DeleteResponseAsync(
            () => _service.DeleteAsync(id, CurrentUserId));
}
