using OfficeBooking.Models.Domain;

namespace OfficeBooking.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetEmployeesAsync();
    }
}