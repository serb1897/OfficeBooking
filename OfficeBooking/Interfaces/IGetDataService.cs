using OfficeBooking.Models.DTO;

namespace OfficeBooking.Interfaces
{
    public interface IGetDataService
    {
        public Task<List<OfficeDTO>> GetOfficesAsync();
        public Task<List<EmployeeDTO>> GetEmployeAsync();
        public Task<List<ReserveDTO>> GetReserveAsync(int roomId, DateTime date);
        public Task<List<RoomDTO>> GetRoomAsync(int officeId);
    }
}
