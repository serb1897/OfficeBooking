namespace OfficeBooking.Models.Domain
{
    public class Room
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public int OfficeId { get; set; }


        private readonly List<Reserve> _reserves = new();
        public IReadOnlyCollection<Reserve> Reserves => _reserves.AsReadOnly();

        public Room(int id, string name, int capacity, int officeId)
        {
            if (capacity <= 0)
                throw new Exception("Capacity must be greater than zero");

            Id = id;
            Name = name;
            Capacity = capacity;
            OfficeId = officeId;
        }

        public void LoadReserves(IEnumerable<Reserve> reserves)
        {
            _reserves.Clear();
            _reserves.AddRange(reserves);
        }

        public void AddReserve(Reserve newReserve, int participantsCount)
        {
            if (participantsCount > Capacity)
                throw new Exception("Room capacity exceeded");

            if (_reserves.Any(r => r.Overlaps(newReserve)))
                throw new Exception("Time slot is already booked");

            _reserves.Add(newReserve);
        }
    }
}