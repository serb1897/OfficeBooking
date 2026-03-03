using System.ComponentModel.DataAnnotations;

namespace OfficeBooking.Models.ORM
{
    public class Room
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public int OfficeId { get; set; }

        public Office Office { get; set; }
        public ICollection<Reserve> Reserves { get; set; }
    }
}
