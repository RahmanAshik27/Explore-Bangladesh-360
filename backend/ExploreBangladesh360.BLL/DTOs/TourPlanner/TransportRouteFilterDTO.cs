using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.DTOs.TourPlanner;

public class TransportRouteFilterDTO : PaginationRequest
{
    [Range(1, int.MaxValue)]
    public int? FromDistrictId { get; set; }

    [Range(1, int.MaxValue)]
    public int? ToDistrictId { get; set; }

    [Range(1, int.MaxValue)]
    public int? DestinationId { get; set; }

    [EnumDataType(typeof(TransportType))]
    public TransportType? TransportType { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? MinFare { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? MaxFare { get; set; }
}