using System.Net;

namespace Application.Common;

public class ApiResponseDto<T>
{
    public bool Success { get; set; }
    public HttpStatusCode StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    public ApiResponseDto() { }

    public ApiResponseDto(bool success, HttpStatusCode statusCode, string message, T? data)
    {
        Success = success;
        StatusCode = statusCode;
        Message = message;
        Data = data;
    }
}