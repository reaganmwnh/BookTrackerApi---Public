using BookTracker.DTOs.Requests;
using BookTracker.DTOs.Responses;

namespace BookTracker.Services.Internal
{
    public interface IUserService
    {
        Task<AppUserResponse> GetCurrentUserAsync();
        Task<RegisterUserResult> RegisterUserAsync(RegisterUserRequest request);
        Task<LoginResult> LoginAsync(LoginUserRequest request);
    }
}