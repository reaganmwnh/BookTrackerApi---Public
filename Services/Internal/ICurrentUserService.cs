
namespace BookTracker.Services.Internal
{
    public interface ICurrentUserService
    {
        Task<int> GetCurrentUserIdAsync();
    }
}
