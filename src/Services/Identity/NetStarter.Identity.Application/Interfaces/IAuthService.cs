using NetStarter.Identity.Application.DTOs;
using NetStarter.Shared.Models;

namespace NetStarter.Identity.Application.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request);
    Task<Result<AuthResponse>> LoginAsync(LoginRequest request);
    Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request);
    Task<Result<UserDto>> GetCurrentUserAsync(Guid userId);
}
