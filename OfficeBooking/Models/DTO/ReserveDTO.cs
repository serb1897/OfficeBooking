namespace OfficeBooking.Models.DTO
{
    public class ReserveDTO
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public string? RoomName { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
