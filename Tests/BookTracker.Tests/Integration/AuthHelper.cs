using System.Net.Http.Json;

namespace BookTracker.Tests.Integration
{
    public static class AuthHelper
    {

        public static async Task<HttpClient> CreateLoggedInClientAsync(ApiFactory factory)
        {
            var username = $"user_{Guid.NewGuid():N}";
            const string password = "Test!2345!";

            var client = factory.CreateClient();
            var register = await client.PostAsJsonAsync("/api/users/register-user", new { Username = username, Password = password });
            register.EnsureSuccessStatusCode();

            var login = await client.PostAsJsonAsync("/api/users/login", new { Username = username, Password = password });
            login.EnsureSuccessStatusCode();

            var token = await login.Content.ReadFromJsonAsync<TokenResponse>();

            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token!.AccessToken);
            return client;

        }

        private record TokenResponse(string AccessToken);
    }
}