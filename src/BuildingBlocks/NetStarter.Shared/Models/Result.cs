namespace NetStarter.Shared.Models;



public class Result
{
    public bool IsSuccess { get; private set; }
    public string? ErrorMessage { get; private set; }
    public int StatusCode { get; private set; }

    public static Result Success(int statusCode = 200)
        => new() { IsSuccess = true, StatusCode = statusCode };

    public static Result Failure(string errorMessage, int statusCode = 400)
        => new() { IsSuccess = false, ErrorMessage = errorMessage, StatusCode = statusCode };
}
