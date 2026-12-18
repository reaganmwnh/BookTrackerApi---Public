using BookTracker.DTOs.Responses;

namespace BookTracker.Services.Internal
{
    public record RegisterUserResult(AppUserResponse? User, Dictionary<string, string[]> Errors)
    {
        public bool Succeeded => User != null;
    }
}
