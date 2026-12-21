using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class UpdatePackageBookingStatusDTO
{
    [StringLength(1000)]
    public string? Reason { get; set; }
}
