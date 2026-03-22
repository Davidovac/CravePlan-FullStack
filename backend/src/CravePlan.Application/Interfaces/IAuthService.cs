using CravePlan.Application.DTOs.Auth;

namespace CravePlan.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResultDto> RegisterAsync(RegisterRequestDto dto);

    Task<AuthResultDto> LoginAsync(LoginRequestDto dto);
}