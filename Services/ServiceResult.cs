namespace AgriConnect.Services
{
    /// <summary>
    /// Standard wrapper returned by service methods so controllers can
    /// map outcomes directly to HTTP status codes without try/catch clutter.
    /// </summary>
    public class ServiceResult<T>
    {
        public bool Success { get; init; }
        public int StatusCode { get; init; }
        public string Message { get; init; } = string.Empty;
        public T? Data { get; init; }

        public static ServiceResult<T> Ok(T data, string message = "Success") => new()
        {
            Success = true,
            StatusCode = StatusCodes.Status200OK,
            Message = message,
            Data = data
        };

        public static ServiceResult<T> Created(T data, string message = "Created") => new()
        {
            Success = true,
            StatusCode = StatusCodes.Status201Created,
            Message = message,
            Data = data
        };

        public static ServiceResult<T> BadRequest(string message) => new()
        {
            Success = false,
            StatusCode = StatusCodes.Status400BadRequest,
            Message = message
        };

        public static ServiceResult<T> Forbidden(string message) => new()
        {
            Success = false,
            StatusCode = StatusCodes.Status403Forbidden,
            Message = message
        };

        public static ServiceResult<T> NotFound(string message) => new()
        {
            Success = false,
            StatusCode = StatusCodes.Status404NotFound,
            Message = message
        };

        public static ServiceResult<T> Conflict(string message) => new()
        {
            Success = false,
            StatusCode = StatusCodes.Status409Conflict,
            Message = message
        };
    }
}
