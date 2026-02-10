namespace NetStarter.Shared.Models;

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public string? ErrorMessage { get; private set; }
    public int StatusCode { get; private set; }

    public static Result<T> Success(T data, int statusCode = 200)
        => new() { IsSuccess = true, Data = data, StatusCode = statusCode };

    public static Result<T> Failure(string errorMessage, int statusCode = 400)
        => new() { IsSuccess = false, ErrorMessage = errorMessage, StatusCode = statusCode };
}
