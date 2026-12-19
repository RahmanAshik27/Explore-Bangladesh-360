
using System;
using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.DAL.Model;

public class GuideBooking
{
    public int Id { get; set; }

    // The guide being booked
    public int GuideProfileId { get; set; }

    public GuideProfile GuideProfile { get; set; } = null!;

    // The tourist making the booking
    [Required]
    public string TouristUserId { get; set; } = string.Empty;

    public ApplicationUser TouristUser { get; set; } = null!;

    // Booking dates
    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    // Number of tourists
    [Range(1, int.MaxValue)]
    public int GroupSize { get; set; } = 1;

    // Calculated by the server
    public decimal TotalPrice { get; set; }

    // Booking status
    public BookingStatus Status { get; set; }
        = BookingStatus.Pending;

    // Optional tourist requests
    [MaxLength(1000)]
    public string? SpecialRequests { get; set; }

    // Record timestamps
    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}

