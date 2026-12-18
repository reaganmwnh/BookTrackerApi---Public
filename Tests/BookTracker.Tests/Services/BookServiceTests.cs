using BookTracker.Data;
using BookTracker.Exceptions;
using BookTracker.Models.DbModels;
using BookTracker.Services.External;
using BookTracker.Services.Internal;
using BookTracker.Tests.Fakes;
using BookTracker.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace BookTracker.Tests.Services
{
    public class BookServiceTests : IDisposable
    {
        private readonly TestDatabase _db = new();
        private readonly FakeCurrentUserService _user = new();
        private readonly FakeIsbnService _isbnService = new();

        public void Dispose() => _db.Dispose();

        [Fact]
        public async Task ImportBook_BookAlreadySaved_ReturnsBook()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);

            var (book, created) = await service.ImportBookFromIsbnAsync(TestData.BookIsbn);
            Assert.NotNull(book);
            Assert.False(created);
            Assert.Equal(0, _isbnService.Calls);
        }

        [Fact]
        public async Task ImportBook_BookNotInIsbn_Throws404()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);

            await Assert.ThrowsAsync<BookNotFoundException>(() => service.ImportBookFromIsbnAsync("9791000000008"));

            Assert.Equal(1, _isbnService.Calls);
        }

        [Fact]
        public async Task ImportBook_BookFound_ReturnsBook()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            _isbnService.Book = new IsbnApiBookDto
            {
                Isbn13 = "9791000000008",
                Title = "Testing Book"
            };
            var service = CreateService(context);

            var (book, created) = await service.ImportBookFromIsbnAsync("9791000000008");
            Assert.NotNull(book);
            Assert.True(created);
            Assert.Equal(1, _isbnService.Calls);

            using var check = _db.CreateContext();
            var result = await check.Books.SingleOrDefaultAsync(b => b.Isbn == "9791000000008");
            Assert.NotNull(result);
        }

        [Fact]
        public async Task ImportBook_IsbnDown_ThrowsIsbnUnavailableException()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            _isbnService.Exception = new IsbnServiceUnavailableException();
            var service = CreateService(context);

            await Assert.ThrowsAsync<IsbnServiceUnavailableException>(() => service.ImportBookFromIsbnAsync("0140449132"));

        }

        [Fact]
        public async Task ImportBook_Isbn10_ImportTwice_ReturnsBookAndCreatedFalse()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            _isbnService.Book = new IsbnApiBookDto
            {
                Isbn13 = "9780140449136",
                Title = "Testing Book"
            };

            var service = CreateService(context);

            var (book, created) = await service.ImportBookFromIsbnAsync("0140449132");
            Assert.NotNull(book);
            Assert.True(created);

            using var secondContext = _db.CreateContext();
            var secondService = CreateService(secondContext);
            var (book2, created2) = await secondService.ImportBookFromIsbnAsync("0140449132");
            Assert.NotNull(book2);
            Assert.False(created2);
        }

        [Theory]
        [InlineData("0306406152")]
        [InlineData("0-306-40615-2")]
        public async Task ImportBook_Isbn10_SeededWithIsbn13_ReturnBookFoundAndCreatedFalse(string isbn)
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;

            var service = CreateService(context);

            var (book, created) = await service.ImportBookFromIsbnAsync(isbn);
            Assert.NotNull(book);
            Assert.False(created);
            Assert.Equal(0, _isbnService.Calls);
        }

        [Fact]
        public async Task GetAllBooks_ReturnsPaginated()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            string[] isbns = ["9780000000002", "9780000000019", "9780000000026", "9780000000033", "9780000000040",
                              "9780000000057", "9780000000064", "9780000000071", "9780000000088", "9780000000095",
                              "9780000000101", "9780000000118", "9780000000125", "9780000000132", "9780000000149",
                              "9780000000156", "9780000000163", "9780000000170", "9780000000187", "9780000000194",
                              "9780000000200", "9780000000217", "9780000000224", "9780000000231", "9780000000248"];

            for (int i = 0; i < 25; i++)
            {
                context.Books.Add(new Book { Title = $"Title{i:D2}", Isbn = isbns[i] });
            }
            context.SaveChanges();

            using var check = _db.CreateContext();
            var service = CreateService(check);
            var response = await service.GetAllBooksAsync(2, 10);

            Assert.NotNull(response);
            Assert.Equal(10, response.Items.Count);
            Assert.Equal(26, response.TotalCount);
            var first = response.Items[0];
            Assert.Equivalent("Title09", first.Title);

        }

        [Fact]
        public async Task ImportBook_SimultaneousLookup_ReturnsBookAndCreatedFalse()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);

            _isbnService.Book = new IsbnApiBookDto
            {
                Isbn13 = "9780140449136",
                Title = "From Isbn"
            };
            _isbnService.OnLookup = () =>
            {
                using var other = _db.CreateContext();
                other.Books.Add(new Book { Isbn = "9780140449136", Title = "Other Request" });
                other.SaveChanges();
            };

            var (book, created) = await service.ImportBookFromIsbnAsync("0140449132");
            Assert.False(created);
            Assert.Equal("Other Request", book.Title);

            using var check = _db.CreateContext();
            var total = await check.Books.CountAsync(b => b.Isbn == "9780140449136");
            Assert.Equal(1, total);
            Assert.Equal(1, _isbnService.Calls);


        }


        private BookService CreateService(AppDbContext context)
        {
            return new BookService(context, _isbnService, _user, NullLogger<BookService>.Instance);
        }
    }
}
