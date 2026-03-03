namespace OfficeBooking.Models.Domain
{
    public class Office
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

        public Office(int id, string name, string address)
        {
            Id = id;
            Name = name;
            Address = address;
        }
    }
}
