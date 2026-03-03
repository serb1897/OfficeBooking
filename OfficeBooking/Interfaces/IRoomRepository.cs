using OfficeBooking.Models.Domain;

namespace OfficeBooking.Interfaces
{
    public interface IRoomRepository
    {
        Task<Room?> GetByIdAsync(int roomId);
        Task<List<Room>> GetByOfficeAsync(int officeId);
        Task SaveAsync(Room room);
    }
}