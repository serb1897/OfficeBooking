using OfficeBooking.Models.Domain;

namespace OfficeBooking.Tests
{
    [TestClass]
    public class RoomTests
    {
        [TestMethod]
        public void AddReserveTest_WHEN_participants_more_then_capacity()
        {
            string error = string.Empty;
            try
            {
                Room room = new Room(1, "Test", 1, 1);
                room.AddReserve(new Reserve(0, 1, 1, DateTime.Now, DateTime.Now.AddHours(1)), 2);
            }
            catch (Exception ex) 
            {
                error = ex.Message;
            }
            Assert.AreEqual("Room capacity exceeded", error);
        }

        [TestMethod]
        public void AddReserveTest_WHEN_capacity_less_zero()
        {
            string error = string.Empty;
            try
            {
                Room room = new Room(1, "Test", -1, 1);
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            Assert.AreEqual("Capacity must be greater than zero", error);
        }

        [TestMethod]
        public void AddReserveTest_WHEN_slot_already_exist()
        {
            string error = string.Empty;
            try
            {
                DateTime startDate = DateTime.Now;
                DateTime endDate = DateTime.Now.AddHours(1);

                Room room = new Room(1, "Test", 5, 1);
                room.AddReserve(new Reserve(0, 1, 1, startDate, endDate), 2);
                room.AddReserve(new Reserve(0, 1, 1, startDate, endDate), 2);
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            Assert.AreEqual("Time slot is already booked", error);
        }

        [TestMethod]
        public void AddReserveTest_WHEN_all_right()
        {
            DateTime now = DateTime.Now;
            Room room = new Room(1, "Test", 5, 1);
            room.AddReserve(new Reserve(0, 1, 1, now, now.AddHours(1)), 2);
            room.AddReserve(new Reserve(0, 1, 1, now.AddHours(3), now.AddHours(4)), 2);
            var count = room.Reserves.Count();
            Assert.AreEqual(2, count);
        }
    }
}
