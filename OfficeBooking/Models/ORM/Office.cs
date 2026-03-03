using System.ComponentModel.DataAnnotations;

namespace OfficeBooking.Models.ORM
{
    public class Office
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

        public ICollection<Room> Rooms { get; set; }
    }
}
