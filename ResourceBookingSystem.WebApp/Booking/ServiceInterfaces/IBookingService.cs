using ResourceBookingSystem.WebApp.Booking.DTOs;
using ResourceBookingSystem.WebApp.Shared.DTOs;

namespace ResourceBookingSystem.WebApp.Booking.ServiceInterfaces;

public interface IBookingService
{
    Task<PaginatedResponse<BookingResponseDto>> GetMyBookingsAsync(
        Guid userId,
        int pageNumber,
        int pageSize,
        bool upcoming);

    Task<BookingResponseDto?> GetByIdAsync(
        Guid bookingId,
        Guid userId);

    Task<PaginatedResponse<BookingResponseDto>> GetAllBookingsAsync(
        int pageNumber,
        int pageSize,
        string? studentId);

    Task<BookingResponseDto?> GetByIdForAdminAsync(Guid bookingId);

    Task<bool> CancelBookingByAdminAsync(Guid bookingId);

    Task<BookingResult> CreateBookingAsync(
        Guid userId,
        BookingRequestDto request);

    Task<BookingResult> UpdateBookingAsync(
        Guid bookingId,
        Guid userId,
        BookingUpdateRequestDto request);

    Task<bool> CancelBookingAsync(
        Guid bookingId,
        Guid userId);
}
