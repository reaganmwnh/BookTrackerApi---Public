using BookTracker.Data;
using BookTracker.DTOs.Requests;
using BookTracker.Exceptions;
using BookTracker.Services.Internal;
using BookTracker.Tests.Fakes;
using BookTracker.Tests.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Tests.Services
{
    public class SettingsServiceTest : IDisposable
    {
        private readonly TestDatabase _db = new();
        private readonly FakeCurrentUserService _user = new();

        [Fact]
        public async Task UpdateSettings_NoUser_ThrowsException()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);
            var request = new UpdateSettingsRequest
            {
                Rating = true,
                Notes = false
            };

            await Assert.ThrowsAsync<UserSettingsNotFoundException>(() => service.UpdateCurrentUserSettingsAsync(request));
        }

        [Fact]
        public async Task UpdateSettings_UpdateChangesFlags()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserTwoId;
            var service = CreateService(context);
            var request = new UpdateSettingsRequest
            {
                Rating = true,
                Notes = true
            };

            var result = await service.UpdateCurrentUserSettingsAsync(request);
            Assert.NotNull(result);

            using var check = _db.CreateContext();
            var settings = await check.Settings.SingleOrDefaultAsync(s => s.AppUserId == TestData.UserTwoId);
            Assert.True(settings.Rating);
            Assert.True(settings.Notes);
        }

        public void Dispose() => _db.Dispose();

        private SettingsService CreateService(AppDbContext context)
        {
            return new SettingsService(context, _user);
        }
    }
}
