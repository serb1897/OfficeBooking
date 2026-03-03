using OfficeBooking.Interfaces;
using OfficeBooking.Models.Domain;
using OfficeBooking.Models.DTO;

namespace OfficeBooking.UseCases
{
    public class BookingService : IBookingService
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IReserveRepository _reserveRepository;

        public BookingService(IRoomRepository roomRepository, IReserveRepository reserveRepository)
        {
            _roomRepository = roomRepository;
            _reserveRepository = reserveRepository;
        }

        public async Task CancelBookingAsync(int reserveId)
        {
            await _reserveRepository.DeleteAsync(reserveId);
        }

        public async Task CreateBookingAsync(CreateBookingRequest request)
        {
            if (request == null)
                throw new Exception("Request not found");

            var room = await _roomRepository.GetByIdAsync(request.RoomId);
            if (room == null)
                throw new Exception("Room not found");

            var existingReserves = await _reserveRepository.GetByRoomAndDateAsync(request.RoomId, request.StartTime.Date);
            room.LoadReserves(existingReserves);

            var employeeBookingsCount = await _reserveRepository.CountEmployeeBookingsAsync(request.EmployeeId, request.StartTime.Date);
            if (employeeBookingsCount >= 3)
                throw new Exception("Employee exceeded daily booking limit");

            var newReserve = new Reserve(0, request.RoomId, request.EmployeeId, request.StartTime, request.EndTime);
            room.AddReserve(newReserve, request.ParticipantsCount);

            await _roomRepository.SaveAsync(room);
        }
    }
}