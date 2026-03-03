using System.ComponentModel.DataAnnotations;

namespace OfficeBooking.Models.ORM
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }

        public ICollection<Reserve> Reserves { get; set; }
    }
}
