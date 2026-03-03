using OfficeBooking.Models.Domain;

namespace OfficeBooking.Interfaces
{
    public interface IReserveRepository
    {
        Task<List<Reserve>> GetByRoomAndDateAsync(int roomId, DateTime date);
        Task<int> CountEmployeeBookingsAsync(int employeeId, DateTime date);
        Task DeleteAsync(int reserveId);
    }
}