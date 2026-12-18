using BookTracker.Exceptions;
using BookTracker.Models.DbModels;
using BookTracker.Services.External;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;
namespace BookTracker.Tests.Integration
{
    public class IsbnIntegrationTests(ApiFactory factory) : IClassFixture<ApiFactory>
    {
        [Fact]
        public async Task ImportIsbn_CreatedWithLocationHeader_ReturnsCreated()
        {
            factory.FakeIsbn.Reset();
            using var client = await AuthHelper.CreateLoggedInClientAsync(factory);
            factory.FakeIsbn.Book = new IsbnApiBookDto { Isbn13 = "9780140449136", Title = "IsbnImportTest" };

            var response = await client.PostAsync($"/api/isbn/import-book-from-isbn/9780140449136", null);
            var location = response.Headers.Location;
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(location);
            Assert.Contains("9780140449136", location.ToString());
        }

        [Fact]
        public async Task ImportIsbn_IsbnAlreadyImported_ReturnsOk()
        {
            factory.FakeIsbn.Reset();
            using var client = await AuthHelper.CreateLoggedInClientAsync(factory);
            factory.FakeIsbn.Book = new IsbnApiBookDto { Isbn13 = "9780804429573", Title = "IsbnImportTest" };

            var response = await client.PostAsync($"/api/isbn/import-book-from-isbn/9780804429573", null);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var secondResponse = await client.PostAsync($"/api/isbn/import-book-from-isbn/9780804429573", null);
            Assert.Equal(HttpStatusCode.OK, secondResponse.StatusCode);
        }

        [Fact]
        public async Task ImportIsbn_BookNotInIsbn_ReturnsNotFound()
        {
            factory.FakeIsbn.Reset();
            using var client = await AuthHelper.CreateLoggedInClientAsync(factory);
            factory.FakeIsbn.Book = null;

            var response = await client.PostAsync($"/api/isbn/import-book-from-isbn/9780142004234", null);
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            var title = problem.Title;
            Assert.Contains("9780142004234", title);
            Assert.Equal(1, factory.FakeIsbn.Calls);
        }

        [Fact]
        public async Task ImportIsbn_IsbnUnavailable_Returns502()
        {
            factory.FakeIsbn.Reset();
            using var client = await AuthHelper.CreateLoggedInClientAsync(factory);
            factory.FakeIsbn.Exception = new IsbnServiceUnavailableException();

            var response = await client.PostAsync($"/api/isbn/import-book-from-isbn/9780140449136", null);
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();

            Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
            Assert.NotNull(problem);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
            Assert.NotNull(problem.Extensions);
        }

        [Fact]
        public async Task ImportIsbn_InvalidIsbn_Returns502()
        {
            factory.FakeIsbn.Reset();
            using var client = await AuthHelper.CreateLoggedInClientAsync(factory);
            factory.FakeIsbn.Book = new IsbnApiBookDto { Isbn13 = "9780140449136", Title = "IsbnImportTest" };

            var response = await client.PostAsync($"/api/isbn/import-book-from-isbn/97801X0449136", null);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal(0, factory.FakeIsbn.Calls);
        }

    }
}
