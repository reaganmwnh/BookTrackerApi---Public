
using BookTracker.Data;
using BookTracker.Exceptions;
using BookTracker.Services.Internal;
using BookTracker.Tests.Fakes;
using BookTracker.Tests.Helpers;
using Microsoft.AspNetCore.Http;

namespace BookTracker.Tests.Services
{
    public class UserServiceTests : IDisposable
    {
        private readonly TestDatabase _db = new();
        private readonly FakeCurrentUserService _user = new();

        [Fact]
        public async Task Authenticated_NoUser_ThrowsUnathenticatedException()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            var service = CreateService(context);

            await Assert.ThrowsAsync<UserNotAuthenticatedException>(() => service.GetCurrentUserIdAsync());
        }

        public void Dispose() => _db.Dispose();

        private CurrentUserService CreateService(AppDbContext context)
        {
            var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
            return new CurrentUserService(accessor, context);
        }
    }
}
