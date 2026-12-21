using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class CreatePackageDepartureDTO
{
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    [Range(1, int.MaxValue)]
    public int TotalSeats { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? PriceOverride { get; set; }

    public DateTime? BookingDeadline { get; set; }
}
