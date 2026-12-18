using BookTracker.DTOs.Responses;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;

namespace BookTracker.Tests.Integration
{
    public class AuthIntegrationTests(ApiFactory factory) : IClassFixture<ApiFactory>
    {
        //default
        const int MaxFailedAttempts = 5;
        [Fact]
        public async Task Login_UserNotLoggedIn_ReturnsUnauthorized()
        {
            using var client = factory.CreateClient();

            var response = await client.GetAsync("/api/reviews/get-all-reviews");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_ReturnsUserReviews_ReturnsOk()
        {
            using var client = await AuthHelper.CreateLoggedInClientAsync(factory);

            var response = await client.GetAsync("/api/reviews/get-all-reviews");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task RegisterUser_SameUsernameTwice_Return400()
        {
            var username = $"user_{Guid.NewGuid():N}";
            const string password = "Test!2345!";

            using var client = factory.CreateClient();
            var register = await client.PostAsJsonAsync("/api/users/register-user", new { Username = username, Password = password });
            register.EnsureSuccessStatusCode();

            var reRegister = await client.PostAsJsonAsync("/api/users/register-user", new { Username = username, Password = password });
            Assert.Equal(HttpStatusCode.BadRequest, reRegister.StatusCode);
        }

        [Fact]
        public async Task Login_WrongPasswordReturns401()
        {
            var username = $"user_{Guid.NewGuid():N}";
            const string password = "Test!2345!";

            using var client = factory.CreateClient();
            var register = await client.PostAsJsonAsync("/api/users/register-user", new { Username = username, Password = password });
            register.EnsureSuccessStatusCode();

            var wrongPassword = await client.PostAsJsonAsync("/api/users/login", new { Username = username, Password = "NotThePassword" });
            Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword.StatusCode);
        }

        [Fact]
        public async Task RegisterUser_NewUser_OnRegisterCreatesUserSettings_ReturnsDefault()
        {
            using var client = await AuthHelper.CreateLoggedInClientAsync(factory);

            var response = await client.GetAsync("/api/settings/get-current-user-settings");
            var settings = await response.Content.ReadFromJsonAsync<SettingsResponse>();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(settings);
            Assert.True(settings.Rating);
            Assert.True(settings.Notes);
            Assert.True(settings.Mood);
            Assert.True(settings.Speed);
            Assert.False(settings.ShareTagData);
            Assert.False(settings.AllowRecommendations);

        }

        [Fact]
        public async Task RegisterUser_DuplicateUsername_Returns400WithUsernameError()
        {
            var username = $"user_{Guid.NewGuid():N}";
            var password = "Test!2345!";
            using var client = factory.CreateClient();
            var register = await client.PostAsJsonAsync("/api/users/register-user", new { Username = username, Password = password });
            register.EnsureSuccessStatusCode();

            var duplicate = await client.PostAsJsonAsync("/api/users/register-user", new { Username = username, Password = password });
            Assert.NotNull(duplicate);
            var problem = await duplicate.Content.ReadFromJsonAsync<ValidationProblemDetails>();

            Assert.Equal(HttpStatusCode.BadRequest, duplicate.StatusCode);
            Assert.NotNull(problem);
            Assert.Contains("Username", problem.Errors.Keys);
        }

        [Fact]
        public async Task RegisterUser_WeakPassword_Returns400()
        {
            var username = $"user_{Guid.NewGuid():N}";
            var password = "123";
            using var client = factory.CreateClient();
            var register = await client.PostAsJsonAsync("/api/users/register-user", new { Username = username, Password = password });
            Assert.NotNull(register);
            var problem = await register.Content.ReadFromJsonAsync<ValidationProblemDetails>();

            Assert.Equal(HttpStatusCode.BadRequest, register.StatusCode);
            Assert.NotNull(problem);
            Assert.Contains("Password", problem.Errors.Keys);
            Assert.True(problem.Errors["Password"].Length > 1);
        }

        [Fact]
        public async Task Login_TooManyFailures_Returns429()
        {
            var username = $"user_{Guid.NewGuid():N}";
            var password = "Test!2345!";
            var wrongPassword = "123";
            using var client = factory.CreateClient();
            var register = await client.PostAsJsonAsync("/api/users/register-user", new { Username = username, Password = password });
            register.EnsureSuccessStatusCode();

            for (int i = 0; i < MaxFailedAttempts; i++)
            {
                var check = await client.PostAsJsonAsync("/api/users/login", new { Username = username, Password = wrongPassword });
                if (i != MaxFailedAttempts - 1) Assert.Equal(HttpStatusCode.Unauthorized, check.StatusCode);
            }

            var lockout = await client.PostAsJsonAsync("/api/users/login", new { Username = username, Password = password });
            Assert.NotNull(lockout);
            var problem = await lockout.Content.ReadFromJsonAsync<ProblemDetails>();

            Assert.Equal(HttpStatusCode.TooManyRequests, lockout.StatusCode);
            Assert.True(problem.Status == 429);
        }
    }
}
