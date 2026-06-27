namespace TaskCo.Application.Common;

public sealed class ApiResponse<T>
{
    public T? Data { get; init; }
    public ApiError? Error { get; init; }

    public static ApiResponse<T> Success(T data) => new() { Data = data };
    public static ApiResponse<T> Fail(string message, string code) => new() { Error = new ApiError(message, code) };
}

public sealed record ApiError(string Message, string Code);
