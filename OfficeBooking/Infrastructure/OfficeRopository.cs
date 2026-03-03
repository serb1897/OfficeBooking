using Microsoft.EntityFrameworkCore;
using OfficeBooking.Interfaces;
using OfficeBooking.Models.ORM;

namespace OfficeBooking.Infrastructure
{
    public class OfficeRopository : IOfficeRopository
    {
        private readonly ApplicationContext _context;

        public OfficeRopository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<List<Models.Domain.Office>> GetOfficesAsync()
        {
            return await _context.Offices.Select(s => new Models.Domain.Office(
                s.Id,
                s.Name,
                s.Address
            )).ToListAsync();
        }
    }
}
