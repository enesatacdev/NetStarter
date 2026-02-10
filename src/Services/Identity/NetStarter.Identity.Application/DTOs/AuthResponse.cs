namespace NetStarter.Identity.Application.DTOs;

public record AuthResponse
{
    public string Token { get; init; } = string.Empty;
    public string RefreshToken { get; init; } = string.Empty;
    public DateTime Expiration { get; init; }
    public UserDto User { get; init; } = null!;
}
