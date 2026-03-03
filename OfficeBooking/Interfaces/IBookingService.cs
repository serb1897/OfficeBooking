using OfficeBooking.Models.DTO;

namespace OfficeBooking.Interfaces
{
    public interface IBookingService
    {
        Task CreateBookingAsync(CreateBookingRequest request);
        Task CancelBookingAsync(int reserveId);
    }
}