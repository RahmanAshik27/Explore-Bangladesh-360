namespace ExploreBangladesh360.BLL.DTOs;

public class DestinationCategoryDTO
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? NameBn { get; set; }

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; }
}