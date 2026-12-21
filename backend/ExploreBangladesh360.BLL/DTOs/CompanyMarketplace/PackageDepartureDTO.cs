using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class PackageDepartureDTO
{
    public int Id { get; set; }
    public int TourPackageId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int TotalSeats { get; set; }
    public int ConfirmedTravelerCount { get; set; }
    public int AvailableSeats { get; set; }
    public decimal? PriceOverride { get; set; }
    public decimal EffectivePrice { get; set; }
    public DateTime? BookingDeadline { get; set; }
    public DepartureStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
