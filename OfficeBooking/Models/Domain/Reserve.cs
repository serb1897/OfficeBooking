namespace OfficeBooking.Models.Domain
{
    public class Reserve
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public string? RoomName { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        private const int MinDurationMinutes = 30;
        private const int MaxDurationHours = 8;

        public Reserve(int id, int roomId, int employeeId, DateTime startTime, DateTime endTime, string? roomName = null, string? employeeName = null)
        {
            if (id < 1)
            {
                if (startTime < DateTime.UtcNow)
                    throw new Exception("Start time in past");

                if (endTime <= startTime)
                    throw new Exception("End must be after start");

                var duration = endTime - startTime;

                if (duration.TotalMinutes < MinDurationMinutes)
                    throw new Exception("Minimum 30 minutes");

                if (duration.TotalHours > MaxDurationHours)
                    throw new Exception("Maximum 8 hours");
            }

            Id = id;
            RoomId = roomId;
            EmployeeId = employeeId;
            StartTime = startTime;
            EndTime = endTime;
            RoomName = roomName;
            EmployeeName = employeeName;
        }

        public bool Overlaps(Reserve other)
        {
            return StartTime < other.EndTime &&
                   EndTime > other.StartTime;
        }
    }
}
