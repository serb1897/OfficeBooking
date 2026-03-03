using Moq;
using OfficeBooking.Interfaces;
using OfficeBooking.Models.Domain;
using OfficeBooking.Models.DTO;
using OfficeBooking.UseCases;

namespace OfficeBooking.Tests
{
    [TestClass]
    public class BookingServiceTests
    {
        [TestMethod]
        public async Task AddReserveTest_WHEN_employee_exceeded_limit()
        {
            string error = string.Empty;
            try
            {
                var roomRepositoryMock = new Mock<IRoomRepository>();
                var reserveRepositoryMock = new Mock<IReserveRepository>();

                var room = new Room(1, "Test Room", 10, 1);

                roomRepositoryMock
                    .Setup(r => r.GetByIdAsync(1))
                    .ReturnsAsync(room);

                roomRepositoryMock
                    .Setup(r => r.SaveAsync(room));

                reserveRepositoryMock
                    .Setup(r => r.GetByRoomAndDateAsync(1, It.IsAny<DateTime>()))
                    .ReturnsAsync(new List<Reserve>());

                reserveRepositoryMock
                    .Setup(r => r.CountEmployeeBookingsAsync(1, It.IsAny<DateTime>()))
                    .ReturnsAsync(3);

                BookingService bookingService = new BookingService(roomRepositoryMock.Object, reserveRepositoryMock.Object);
                var request = new CreateBookingRequest()
                {
                    EmployeeId = 1,
                    RoomId = 1,
                    StartTime = DateTime.Now.AddMinutes(25),
                    EndTime = DateTime.Now.AddHours(1),
                    ParticipantsCount = 4
                };
                await bookingService.CreateBookingAsync(request);
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            Assert.AreEqual("Employee exceeded daily booking limit", error);
        }
    }
}
