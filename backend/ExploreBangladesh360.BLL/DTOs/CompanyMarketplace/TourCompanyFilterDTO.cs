using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class TourCompanyFilterDTO : PaginationRequest
{
    [StringLength(150)]
    public string? Search { get; set; }

    [Range(1, int.MaxValue)]
    public int? DistrictId { get; set; }
}
