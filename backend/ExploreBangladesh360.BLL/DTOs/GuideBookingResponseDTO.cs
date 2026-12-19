
using System;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.DTOs;

public class GuideBookingResponseDTO
{
    public int Id { get; set; }

    public int GuideProfileId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int GroupSize { get; set; }

    public decimal TotalPrice { get; set; }

    public BookingStatus Status { get; set; }

    public string? SpecialRequests { get; set; }

    public DateTime CreatedAt { get; set; }
}
