using BookTracker.Services.Internal;

namespace BookTracker.Tests.Fakes
{
    public class FakeCurrentUserService : ICurrentUserService
    {
        public int UserId { get; set; } = 1;
        public Task<int> GetCurrentUserIdAsync()
        {
            return Task.FromResult(UserId);
        }
    }
}
