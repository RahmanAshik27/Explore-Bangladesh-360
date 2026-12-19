namespace ExploreBangladesh360.BLL.DTOs;

public class DestinationListDTO
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? NameBn { get; set; }

    public string ShortDescription { get; set; } = string.Empty;

    public int DivisionId { get; set; }

    public string DivisionName { get; set; } = string.Empty;

    public int DistrictId { get; set; }

    public string DistrictName { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string? CoverImageUrl { get; set; }

    public decimal? EstimatedEntryFee { get; set; }

    public int? RecommendedVisitMinutes { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsHiddenGem { get; set; }

    public bool IsPublished { get; set; }
}