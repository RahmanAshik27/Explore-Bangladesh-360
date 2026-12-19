
using ExploreBangladesh360.BLL.DTOs;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface IGuideBookingService
{
    // Tourist requests a guide booking
    Task<GuideBookingResponseDTO> CreateAsync(
        string touristUserId,
        CreateGuideBookingDTO dto);

    // Tourist or guide views their bookings
    Task<IReadOnlyList<GuideBookingResponseDTO>>
        GetMyBookingsAsync(string userId);

    // Guide confirms a booking
    Task<GuideBookingResponseDTO> ConfirmAsync(
        int bookingId,
        string guideUserId);

    // Guide rejects a booking
    Task<GuideBookingResponseDTO> RejectAsync(
        int bookingId,
        string guideUserId);

    // Authorized user cancels a booking
    Task<GuideBookingResponseDTO> CancelAsync(
        int bookingId,
        string userId);

    // Guide marks a booking completed
    Task<GuideBookingResponseDTO> CompleteAsync(
        int bookingId,
        string guideUserId);
}
