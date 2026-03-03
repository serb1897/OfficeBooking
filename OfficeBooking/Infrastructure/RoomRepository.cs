using Microsoft.EntityFrameworkCore;
using OfficeBooking.Interfaces;
using OfficeBooking.Models.ORM;

namespace OfficeBooking.Infrastructure
{
    public class RoomRepository : IRoomRepository
    {
        private readonly ApplicationContext _context;

        public RoomRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<Models.Domain.Room?> GetByIdAsync(int roomId)
        {
            return await _context.Rooms.Where(w => w.Id == roomId).Select(s => new Models.Domain.Room(s.Id, s.Name, s.Capacity, s.OfficeId)).FirstOrDefaultAsync();
        }

        public async Task SaveAsync(Models.Domain.Room room)
        {
            foreach (var reserve in room.Reserves)
            {
                var exists = await _context.Reserves
                    .AnyAsync(r =>
                        r.RoomId == room.Id &&
                        r.StartTime == reserve.StartTime &&
                        r.EndTime == reserve.EndTime);

                if (!exists)
                {
                    await _context.Reserves.AddAsync(new Reserve()
                    {
                        EmployeeId = reserve.EmployeeId,
                        RoomId = room.Id,
                        StartTime = reserve.StartTime,
                        EndTime = reserve.EndTime
                    });
                    await _context.SaveChangesAsync();
                }
            }
        }

        public async Task<List<Models.Domain.Room>> GetByOfficeAsync(int officeId) 
        {
            return await _context.Rooms.Where(w => w.OfficeId == officeId).Select(s => new Models.Domain.Room(s.Id, s.Name, s.Capacity, s.OfficeId)).ToListAsync();
        }
    }
}
