using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploreBangladesh360.API.Controllers;

[ApiController]
[Route("api/tourcompanies")]
public class TourCompaniesController
    : CompanyMarketplaceControllerBase
{
    private readonly ITourCompanyService _service;

    public TourCompaniesController(ITourCompanyService service)
    {
        _service = service;
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Tourist)]
    public Task<IActionResult> Create(CreateTourCompanyDTO dto)
        => RespondAsync(
            () => _service.CreateAsync(CurrentUserId, dto), 201);

    [HttpGet]
    [AllowAnonymous]
    public Task<IActionResult> GetAll(
        [FromQuery] TourCompanyFilterDTO filter)
        => RespondAsync(() => _service.GetAllAsync(filter));

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public Task<IActionResult> GetById(int id)
        => RespondAsync(() => _service.GetByIdAsync(id));

    [HttpGet("me")]
    [Authorize]
    public Task<IActionResult> GetMine(
        [FromQuery] TourCompanyFilterDTO filter)
        => RespondAsync(
            () => _service.GetMineAsync(CurrentUserId, filter));

    [HttpPut("{id:int}")]
    [Authorize]
    public Task<IActionResult> Update(
        int id, UpdateTourCompanyDTO dto)
        => RespondAsync(
            () => _service.UpdateAsync(id, CurrentUserId, dto));

    [HttpGet("pending")]
    [Authorize(Roles = AppRoles.Admin)]
    public Task<IActionResult> GetPending(
        [FromQuery] TourCompanyFilterDTO filter)
        => RespondAsync(
            () => _service.GetPendingAsync(CurrentUserId, filter));

    [HttpPut("{id:int}/approve")]
    [Authorize(Roles = AppRoles.Admin)]
    public Task<IActionResult> Approve(int id)
        => RespondAsync(() => _service.ReviewAsync(
            id, CurrentUserId, VerificationStatus.Approved,
            new ReviewTourCompanyDTO()));

    [HttpPut("{id:int}/reject")]
    [Authorize(Roles = AppRoles.Admin)]
    public Task<IActionResult> Reject(
        int id, ReviewTourCompanyDTO dto)
        => RespondAsync(() => _service.ReviewAsync(
            id, CurrentUserId, VerificationStatus.Rejected, dto));

    [HttpPut("{id:int}/suspend")]
    [Authorize(Roles = AppRoles.Admin)]
    public Task<IActionResult> Suspend(
        int id, ReviewTourCompanyDTO dto)
        => RespondAsync(() => _service.ReviewAsync(
            id, CurrentUserId, VerificationStatus.Suspended, dto));
}
