
using BookTracker.Exceptions;
using BookTracker.Mappings;
using BookTracker.Services.External;
using BookTracker.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net;
using System.Text;

namespace BookTracker.Tests.Http
{
    public class IsbnHttpTests 
    {
        public const string BookTitle = "IsbnHttpTest";
        public const string Isbn13 = "9780140449136";
        public const string Authors = "author1, author2";
        public const string CoverImageUrl = "image/url";
        public static readonly DateOnly PublishDate = new(2004, 5, 16);

        [Fact]
        public async Task GetBookByIsbnAsync_NotFound_ReturnsNull()
        {
           using var handler = new FakeHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));
            var service = CreateService(handler);

            var book = await service.GetBookByIsbnAsync("9780306406157");
            Assert.Null(book);
        }

        [Theory]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.InternalServerError)]
        public async Task GetBookByIsbnAsync_ServerError_ThrowIsbnServiceUnavailable(HttpStatusCode code)
        {
            using var handler = new FakeHttpHandler(_ => new HttpResponseMessage(code));
            var service = CreateService(handler);

            await Assert.ThrowsAsync<IsbnServiceUnavailableException>(() => service.GetBookByIsbnAsync("9780306406157"));
        }

        [Fact]
        public async Task GetBookByIsbnAsync_NetworkDown_ThrowHttpRequestException()
        {
            using var handler = new FakeHttpHandler(_ => throw new HttpRequestException());
            var service = CreateService(handler);

            await Assert.ThrowsAsync<IsbnServiceUnavailableException>(() => service.GetBookByIsbnAsync("9780306406157"));
        }

            [Fact]
        public async Task GetBookByIsbnAsync_NetworkTimeout_ThrowHttpRequestException()
        {
            using var handler = new FakeHttpHandler(_ => throw new TaskCanceledException());
            var service = CreateService(handler);

            await Assert.ThrowsAsync<IsbnServiceUnavailableException>(() => service.GetBookByIsbnAsync("9780306406157"));
        }


        [Fact]
        public async Task GetBookByIsbnAsync_BookFoundWithContent()
        {
            using var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(BookJson, Encoding.UTF8, "application/json")
            };
            using var handler = new FakeHttpHandler(_ => response);
          
            var service = CreateService(handler);

            var book = await service.GetBookByIsbnAsync("9780140449136");
            Assert.NotNull(book);
            Assert.Equal(BookTitle, book.Title);
            Assert.Equal(Isbn13, book.Isbn13);
            //Assert.Equal(Authors, book.Authors);
            //Assert.Equal(PublishDate, book.DatePublished);
            Assert.Equal(CoverImageUrl, book.ImageUrl);
        }

        [Fact]
        public async Task GetBookByIsbnAsync_BookFoundWithoutContent()
        {
            using var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json")
            };
            using var handler = new FakeHttpHandler(_ => response);

            var service = CreateService(handler);

            var book = await service.GetBookByIsbnAsync("9791000000008");
            Assert.Null(book);
        }

        [Fact]
        public async Task GetBookByIsbnAsync_UrlSent()
        {
            using var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json")
            };
            using var handler = new FakeHttpHandler(_ => response);

            var service = CreateService(handler);

            var book = await service.GetBookByIsbnAsync("9780306406157");
            Assert.Contains("book/9780306406157", handler.LastRequest!.RequestUri!.ToString());
        }

        [Fact]
        public async Task GetBookByIsbnAsync_JsonException()
        {
            using var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = {}
            };
            using var handler = new FakeHttpHandler(_ => response);

            var service = CreateService(handler);

            await Assert.ThrowsAsync<IsbnServiceUnavailableException>(() => service.GetBookByIsbnAsync("9780306406157"));
        }

        [Fact]
        public async Task SearchBooksAsync_UrlSent()
        {
            using var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{ "books" :[] }""", Encoding.UTF8, "application/json")
            };
            using var handler = new FakeHttpHandler(_ => response);

            var service = CreateService(handler);

            var book = await service.SearchBooksAsync("dune");
            Assert.Contains("/books/dune?page=1&pageSize=10", handler.LastRequest!.RequestUri!.ToString());
        }


        private static IsbnService CreateService(FakeHttpHandler handler)
        => new IsbnService(new HttpClient(handler) { BaseAddress = new Uri("https://isbndb.test/") }, NullLogger<IsbnService>.Instance);


        private const string BookJson = """
    
        {
        "book": {
            "title": "IsbnHttpTest",
            "isbn13": "9780140449136",
            "isbn10": "0140449132",
            "authors": ["author1", "author2"],
            "synopsis": "This is a synopsis",
            "excerpt": "This is an excerpt",
            "publisher": "Publisher", 
            "date_published": "2004-05-16",
            "pages": 14,
            "image": "image/url"
            }
        }
        """;

    }
}

