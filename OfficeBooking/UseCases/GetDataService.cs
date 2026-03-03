using OfficeBooking.Infrastructure;
using OfficeBooking.Interfaces;
using OfficeBooking.Models.DTO;

namespace OfficeBooking.UseCases
{
    public class GetDataService : IGetDataService
    {
        private readonly IOfficeRopository _officeRopository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IReserveRepository _reserveRepository;

        public GetDataService(IOfficeRopository officeRopository, IEmployeeRepository employeeRepository, IRoomRepository roomRepository, IReserveRepository reserveRepository) 
        { 
            _employeeRepository = employeeRepository;
            _officeRopository = officeRopository;
            _reserveRepository = reserveRepository;
            _roomRepository = roomRepository;
        }

        public async Task<List<EmployeeDTO>> GetEmployeAsync()
        {
            var employees = await _employeeRepository.GetEmployeesAsync();

            return employees.Select(o => new EmployeeDTO
            {
                Id = o.Id,
                Name = o.Name,
                Position = o.Position
            }).ToList();
        }

        public async Task<List<OfficeDTO>> GetOfficesAsync()
        {
            var offices = await _officeRopository.GetOfficesAsync();

            return offices.Select(o => new OfficeDTO
            {
                Id = o.Id,
                Name = o.Name,
                Address = o.Address
            }).ToList();
        }

        public async Task<List<ReserveDTO>> GetReserveAsync(int roomId, DateTime date)
        {
            var reserves = await _reserveRepository.GetByRoomAndDateAsync(roomId, date);

            return reserves.Select(o => new ReserveDTO
            {
                Id = o.Id,
                EmployeeId = o.EmployeeId,
                StartTime = o.StartTime,
                EndTime = o.EndTime,
                RoomId = o.RoomId,
                EmployeeName = o.EmployeeName,
                RoomName = o.RoomName
            }).ToList();
        }

        public async Task<List<RoomDTO>> GetRoomAsync(int officeId)
        {
            var offices = await _roomRepository.GetByOfficeAsync(officeId);

            return offices.Select(o => new RoomDTO
            {
                Id = o.Id,
                Name = o.Name,
                OfficeId = o.OfficeId,
                Capacity = o.Capacity
            }).ToList();
        }
    }
}
