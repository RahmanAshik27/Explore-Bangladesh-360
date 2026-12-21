namespace ExploreBangladesh360.DAL.Model;

public class PackageItinerary
{
    public int Id { get; set; }

    public int TourPackageId { get; set; }

    public int? DestinationId { get; set; }

    public int DayNumber { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    public int SortOrder { get; set; }

    public TourPackage TourPackage { get; set; } = null!;

    public Destination? Destination { get; set; }
}
