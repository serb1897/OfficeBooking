namespace OfficeBooking.Models.DTO
{
    public class CreateBookingRequest
    {
        /// <summary>
        /// Id room
        /// </summary>
        public int RoomId { get; set; }
        /// <summary>
        /// Id employee
        /// </summary>
        public int EmployeeId { get; set; }
        /// <summary>
        /// DateTime start
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// DateTime end
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// Count of participants
        /// </summary>
        public int ParticipantsCount { get; set; }
    }
}
