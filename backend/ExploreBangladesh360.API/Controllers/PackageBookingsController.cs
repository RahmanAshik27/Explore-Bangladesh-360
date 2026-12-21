using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ExploreBangladesh360.API.Controllers;

[ApiController]
[Authorize]
[Route("api/packagebookings")]
public class PackageBookingsController
    : CompanyMarketplaceControllerBase
{
    private readonly IPackageBookingService _service;

    public PackageBookingsController(IPackageBookingService service)
    {
        _service = service;
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Tourist)]
    public Task<IActionResult> Create(
        CreatePackageBookingDTO dto)
        => RespondAsync(
            () => _service.CreateAsync(CurrentUserId, dto), 201);

    [HttpGet("me")]
    [Authorize(Roles = AppRoles.Tourist)]
    public Task<IActionResult> GetMine(
        [FromQuery] PaginationRequest request)
        => RespondAsync(
            () => _service.GetMineAsync(CurrentUserId, request));

    [HttpGet("company")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> GetCompany(
        [FromQuery] PaginationRequest request)
        => RespondAsync(
            () => _service.GetCompanyAsync(CurrentUserId, request));

    [HttpGet("{id:int}")]
    public Task<IActionResult> GetById(int id)
        => RespondAsync(
            () => _service.GetByIdAsync(id, CurrentUserId));

    [HttpPut("{id:int}/confirm")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Confirm(int id)
        => RespondAsync(() => _service.ChangeStatusAsync(
            id, CurrentUserId, BookingStatus.Confirmed,
            new UpdatePackageBookingStatusDTO()));

    [HttpPut("{id:int}/reject")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Reject(
        int id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)]
        UpdatePackageBookingStatusDTO? dto)
        => RespondAsync(() => _service.ChangeStatusAsync(
            id, CurrentUserId, BookingStatus.Rejected,
            dto ?? new UpdatePackageBookingStatusDTO()));

    [HttpPut("{id:int}/cancel")]
    public Task<IActionResult> Cancel(
        int id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)]
        UpdatePackageBookingStatusDTO? dto)
        => RespondAsync(() => _service.ChangeStatusAsync(
            id, CurrentUserId, BookingStatus.Cancelled,
            dto ?? new UpdatePackageBookingStatusDTO()));

    [HttpPut("{id:int}/complete")]
    [Authorize(Roles = AppRoles.TourCompany)]
    public Task<IActionResult> Complete(int id)
        => RespondAsync(() => _service.ChangeStatusAsync(
            id, CurrentUserId, BookingStatus.Completed,
            new UpdatePackageBookingStatusDTO()));
}
