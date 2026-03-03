using Microsoft.EntityFrameworkCore;
using OfficeBooking.Interfaces;
using OfficeBooking.Models.ORM;

namespace OfficeBooking.Infrastructure
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationContext _context;

        public EmployeeRepository(ApplicationContext context) 
        {
            _context = context;
        }

        public async Task<List<Models.Domain.Employee>> GetEmployeesAsync()
        {
            return await _context.Employees.Select(s => new Models.Domain.Employee(
                s.Id,
                s.Name,
                s.Position
            )).ToListAsync();
        }
    }
}
