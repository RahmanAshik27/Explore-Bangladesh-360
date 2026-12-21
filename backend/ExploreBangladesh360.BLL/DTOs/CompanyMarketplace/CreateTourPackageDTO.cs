using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class CreateTourPackageDTO : UpdateTourPackageDTO
{
    [Range(1, int.MaxValue)]
    public int TourCompanyId { get; set; }
}
