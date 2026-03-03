using OfficeBooking.Models.Domain;

namespace OfficeBooking.Tests
{
    [TestClass]
    public class ReserveTests
    {
        [TestMethod]
        public void CreateReserve_WHEN_startTime_in_past() 
        {
            string error = string.Empty;
            try
            {
                Reserve room = new Reserve(0, 1, 1, DateTime.Now.AddDays(-1), DateTime.Now);
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            Assert.AreEqual("Start time in past", error);
        }

        [TestMethod]
        public void CreateReserve_WHEN_end_before_start()
        {
            string error = string.Empty;
            try
            {
                Reserve room = new Reserve(0, 1, 1, DateTime.Now.AddDays(1), DateTime.Now);
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            Assert.AreEqual("End must be after start", error);
        }

        [TestMethod]
        public void CreateReserve_WHEN_time_less_30_minutes()
        {
            string error = string.Empty;
            try
            {
                Reserve room = new Reserve(0, 1, 1, DateTime.Now.AddMinutes(25), DateTime.Now.AddMinutes(30));
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            Assert.AreEqual("Minimum 30 minutes", error);
        }

        [TestMethod]
        public void CreateReserve_WHEN_time_more_8_hours()
        {
            string error = string.Empty;
            try
            {
                Reserve room = new Reserve(0, 1, 1, DateTime.Now.AddMinutes(25), DateTime.Now.AddDays(1));
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            Assert.AreEqual("Maximum 8 hours", error);
        }

        [TestMethod]
        public void CreateReserve_WHEN_all_right()
        {
            Reserve room = new Reserve(0, 1, 1, DateTime.Now.AddHours(2), DateTime.Now.AddHours(3));
            Assert.IsNotNull(room);
        }
    }
}
