namespace OfficeBooking.Models.DTO
{
    public class ApiResult
    {
        public bool State { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
        public ApiResult() { }
        public ApiResult(bool state, string message) { State = state; Message = message; }
    }
}
