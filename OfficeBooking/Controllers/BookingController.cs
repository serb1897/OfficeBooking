using Microsoft.AspNetCore.Mvc;
using OfficeBooking.Interfaces;
using OfficeBooking.Models.DTO;

namespace OfficeBooking.Controllers
{
    /// <summary>
    /// Booking offices API
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IGetDataService _getDataService;
        private readonly IBookingService _bookingService;

        public BookingController(IGetDataService getDataService, IBookingService bookingService)
        {
            _getDataService = getDataService;
            _bookingService = bookingService;
        }

        /// <summary>
        /// Get offices info
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetOffices")]
        public async Task<IActionResult> GetOffices()
        {
            try
            {
                var offices = await _getDataService.GetOfficesAsync();
                return Ok(new ApiResult() { State = true, Data = offices });
            }
            catch (Exception ex) 
            {
                return StatusCode(500, new ApiResult(false, ex.Message));
            }
        }

        /// <summary>
        /// Get company's employees
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetEmployees")]
        public async Task<IActionResult> GetEmployees()
        {
            try
            {
                var employees = await _getDataService.GetEmployeAsync();
                return Ok(new ApiResult() { State = true, Data = employees });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResult(false, ex.Message));
            }
        }

        /// <summary>
        /// Get rooms by office
        /// </summary>
        /// <param name="officeId">Id office</param>
        /// <returns></returns>
        [HttpGet("GetRooms")]
        public async Task<IActionResult> GetRooms(int officeId) 
        {
            try
            {
                var rooms = await _getDataService.GetRoomAsync(officeId);
                return Ok(new ApiResult() { State = true, Data = rooms });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResult(false, ex.Message));
            }
        }

        /// <summary>
        /// Get reserves by room and date
        /// </summary>
        /// <param name="roomId">Id room</param>
        /// <param name="date">Date start</param>
        /// <returns></returns>
        [HttpGet("GetReserves")]
        public async Task<IActionResult> GetReserves(int roomId, DateTime date)
        {
            try
            {
                var rooms = await _getDataService.GetReserveAsync(roomId, date);
                return Ok(new ApiResult() { State = true, Data = rooms });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResult(false, ex.Message));
            }
        }

        /// <summary>
        /// Cancel booking
        /// </summary>
        /// <param name="reserveId"></param>
        /// <returns></returns>
        [HttpDelete("{reserveId}")]
        public async Task<IActionResult> CancelBooking(int reserveId) 
        {
            try
            {
                await _bookingService.CancelBookingAsync(reserveId);
                return Ok(new ApiResult() { State = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResult(false, ex.Message));
            }
        }

        /// <summary>
        /// Create booking
        /// </summary>
        /// <param name="request">Request</param>
        /// <returns></returns>
        [HttpPost("CreateBooking")]
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingRequest request)
        {
            try
            {
                await _bookingService.CreateBookingAsync(request);
                return Ok(new ApiResult() { State = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResult(false, ex.Message));
            }
        }
    }
}
