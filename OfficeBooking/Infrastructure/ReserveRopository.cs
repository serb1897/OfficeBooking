using Microsoft.EntityFrameworkCore;
using OfficeBooking.Interfaces;
using OfficeBooking.Models.ORM;

namespace OfficeBooking.Infrastructure
{
    public class ReserveRopository : IReserveRepository
    {
        private readonly ApplicationContext _context;

        public ReserveRopository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<int> CountEmployeeBookingsAsync(int employeeId, DateTime date)
        {
            var start = date.Date;
            var end = start.AddDays(1);

            return await _context.Reserves.Where(w => w.EmployeeId == employeeId && w.StartTime >= start && w.StartTime < end).CountAsync();
        }

        public async Task DeleteAsync(int reserveId)
        {
            var reserve = await _context.Reserves.Where(w => w.Id == reserveId).FirstOrDefaultAsync();
            if (reserve != null) 
            { 
                _context.Reserves.Remove(reserve);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Models.Domain.Reserve>> GetByRoomAndDateAsync(int roomId, DateTime date)
        {
            var start = date.Date;
            var end = start.AddDays(1);

            return await (from rs in _context.Reserves
                          join rm in _context.Rooms on rs.RoomId equals rm.Id
                          join em in _context.Employees on rs.EmployeeId equals em.Id
                          where rs.RoomId == roomId && rs.StartTime >= start && rs.StartTime < end
                          select new Models.Domain.Reserve(rs.Id, rs.RoomId, rs.EmployeeId, rs.StartTime, rs.EndTime, rm.Name, em.Name)).ToListAsync();
        }
    }
}
