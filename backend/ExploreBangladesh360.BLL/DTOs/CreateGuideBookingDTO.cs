
using System;
using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.BLL.DTOs;

public class CreateGuideBookingDTO
{
    [Range(1, int.MaxValue)]
    public int GuideProfileId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    [Range(1, int.MaxValue)]
    public int GroupSize { get; set; }

    [MaxLength(1000)]
    public string? SpecialRequests { get; set; }
}
