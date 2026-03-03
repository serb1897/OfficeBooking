using OfficeBooking.Models.Domain;

namespace OfficeBooking.Interfaces
{
    public interface IOfficeRopository
    {
        Task<List<Office>> GetOfficesAsync();
    }
}
