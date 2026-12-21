using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Model;

namespace ExploreBangladesh360.BLL.Services;

internal static class PackageDepartureRules
{
    public static DateTime? ToUtc(DateTime? value)
    {
        if (!value.HasValue)
            return null;

        return value.Value.Kind switch
        {
            DateTimeKind.Utc => value.Value,
            DateTimeKind.Local => value.Value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(
                value.Value, DateTimeKind.Utc)
        };
    }

    public static void Validate(
        CreatePackageDepartureDTO dto, TourPackage package)
    {
        CompanyMarketplaceRules.Validate(dto);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (dto.StartDate <= today)
            throw new ValidationException(
                "Departure must start on a future date.");

        if (dto.EndDate < dto.StartDate)
            throw new ValidationException(
                "End date cannot precede start date.");

        int days = dto.EndDate.DayNumber
            - dto.StartDate.DayNumber + 1;

        if (days != package.DurationDays)
            throw new ValidationException(
                "Departure dates must match package duration.");

        if (dto.TotalSeats < package.MinTravelers)
            throw new ValidationException(
                "Seats must support the minimum traveler count.");

        if (dto.PriceOverride.HasValue
            && decimal.Round(dto.PriceOverride.Value, 2)
                != dto.PriceOverride.Value)
        {
            throw new ValidationException(
                "Price can have at most two decimal places.");
        }

        var deadline = ToUtc(dto.BookingDeadline);
        var departureStart = dto.StartDate.ToDateTime(
            TimeOnly.MinValue, DateTimeKind.Utc);

        if (deadline.HasValue &&
            (deadline.Value <= DateTime.UtcNow
                || deadline.Value >= departureStart))
        {
            throw new ValidationException(
                "Booking deadline must be in the future and before departure.");
        }
    }

    public static void EnsureBookable(
        PackageDeparture departure,
        TourPackage package,
        bool requirePublished)
    {
        if (!package.IsActive ||
            !CompanyMarketplaceRules.IsApproved(package.TourCompany)
            || !package.TourCompany.OwnerUser.IsActive)
        {
            throw new ConflictException(
                "Company or package is inactive.");
        }

        if (requirePublished &&
            (!package.IsPublished || !package.Destination.IsPublished))
        {
            throw new ConflictException(
                "Package is not published.");
        }

        if (departure.Status != DepartureStatus.Scheduled)
            throw new ConflictException(
                "Departure is not open for bookings.");

        if (departure.StartDate
            <= DateOnly.FromDateTime(DateTime.UtcNow))
        {
            throw new ConflictException(
                "Departure has already started.");
        }

        if (departure.BookingDeadline.HasValue
            && departure.BookingDeadline.Value <= DateTime.UtcNow)
        {
            throw new ConflictException(
                "Booking deadline has passed.");
        }
    }
}
