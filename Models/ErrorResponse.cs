namespace OrderFlow.API.Models
{
    // Standard error format returned for all unhandled exceptions
    public class ErrorResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Details { get; set; } // only shown in Development
    }
}
