namespace ExploreBangladesh360.BLL.DTOs;

public class DistrictDTO
{
    public int Id { get; set; }

    public int DivisionId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? NameBn { get; set; }

    public string? Description { get; set; }

    public string? CoverImageUrl { get; set; }
}