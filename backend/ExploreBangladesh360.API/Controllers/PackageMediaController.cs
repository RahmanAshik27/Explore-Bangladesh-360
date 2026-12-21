using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreBangladesh360.API.Controllers;

[ApiController]
[Route("api/packagemedia")]
public class PackageMediaController
    : CompanyMarketplaceControllerBase
{
    private readonly IPackageMediaService _service;

    public PackageMediaController(IPackageMediaService service)
    {
        _service = service;
    }

    [HttpGet("/api/tourpackages/{packageId:int}/media")]
    [AllowAnonymous]
    public Task<IActionResult> GetAll(int packageId)
        => RespondAsync(
            () => _service.GetAllAsync(packageId));

    [HttpPost("/api/tourpackages/{packageId:int}/media")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Create(
        int packageId, CreatePackageMediaDTO dto)
        => RespondAsync(
            () => _service.CreateAsync(
                packageId, CurrentUserId, dto), 201);

    [HttpPut("{id:int}/cover")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> SetCover(int id)
        => RespondAsync(
            () => _service.SetCoverAsync(id, CurrentUserId));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Delete(int id)
        => DeleteResponseAsync(
            () => _service.DeleteAsync(id, CurrentUserId));
}
