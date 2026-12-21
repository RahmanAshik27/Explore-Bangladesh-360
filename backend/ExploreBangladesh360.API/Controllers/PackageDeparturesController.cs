using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreBangladesh360.API.Controllers;

[ApiController]
[Route("api/packagedepartures")]
public class PackageDeparturesController
    : CompanyMarketplaceControllerBase
{
    private readonly IPackageDepartureService _service;

    public PackageDeparturesController(
        IPackageDepartureService service)
    {
        _service = service;
    }

    [HttpGet("/api/tourpackages/{packageId:int}/departures")]
    [AllowAnonymous]
    public Task<IActionResult> GetAll(int packageId)
        => RespondAsync(
            () => _service.GetAllAsync(packageId));

    [HttpPost("/api/tourpackages/{packageId:int}/departures")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Create(
        int packageId, CreatePackageDepartureDTO dto)
        => RespondAsync(
            () => _service.CreateAsync(
                packageId, CurrentUserId, dto), 201);

    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Update(
        int id, UpdatePackageDepartureDTO dto)
        => RespondAsync(
            () => _service.UpdateAsync(id, CurrentUserId, dto));

    [HttpPut("{id:int}/cancel")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Cancel(int id)
        => RespondAsync(
            () => _service.CancelAsync(id, CurrentUserId));
}
