using BookTracker.Services.External;
using BookTracker.Mappings;

namespace BookTracker.Tests.Unit
{
    public class BookMappingTests
    {
        [Theory]
        [InlineData("2004-09-30", 2004, 9, 30)]
        [InlineData("2004-09", 2004, 9, 1)]
        [InlineData("2004", 2004, 1, 1)]
        [InlineData("2004-09-30T00:00:00", 2004, 9, 30)]
        public void ToEntity_PublishDateFormats_ParsedToDateOnly(string input, int year, int month, int day)
        {
            var dto = new IsbnApiBookDto { Title = "Any", DatePublished = input };

            var book = dto.ToEntity("123");

            Assert.Equal(new DateOnly(year, month, day), book.PublishDate);
        }

        [Theory]
        [InlineData("not a date")]
        [InlineData("c2004")]
        [InlineData(" ")]
        [InlineData("")]
        [InlineData((string?)null)]
        public void ToEntity_InvalidPublishDate_ReturnsNull(string? input)
        {
            var dto = new IsbnApiBookDto { Title = "Any", DatePublished = input };

            var book = dto.ToEntity("123");
            Assert.Null(book.PublishDate);
        }

        [Theory]
        [InlineData((string?)null)]
        [InlineData("")]
        [InlineData("     ")]
        public void ToEntity_UnknownTitle_ReturnsUnknown(string? input)
        {
            var dto = new IsbnApiBookDto { Title = input };
            var book = dto.ToEntity("123");
            Assert.Equal("Unknown Title", book.Title);
        }

        [Theory]
        [MemberData(nameof(IsbnPriority))]
        public void ToEntity_IsbnSelect_PicksPriority(string? isbn13, string? isbn10, string fallback, string expected)
        {
            var dto = new IsbnApiBookDto { Isbn13 = isbn13, Isbn10 = isbn10 };
            var book = dto.ToEntity(fallback);
            Assert.Equal(expected, book.Isbn);
        }

        public static TheoryData<string?, string?, string, string> IsbnPriority => new()
        {
            {"9780140449136", "0140449132", "9780306406157", "9780140449136" },
            {"", "0140449132", "9780306406157", "9780140449136" },
            {null, "0140449132", "9780306406157", "9780140449136" },
            {"9780140449136", "", "9780306406157", "9780140449136" },
            {"9780140449136", null, "9780306406157", "9780140449136" },
            {null, null, "9780306406157", "9780306406157" },
        };

        [Theory]
        [MemberData(nameof(MultipleAuthors))]
        public void ToEntity_MultipleAuthors(List<string?> authors, string? expected)
        {
            var dto = new IsbnApiBookDto { Authors = authors };
            var book = dto.ToEntity("123");
            Assert.Equal(expected, book.Author);
        }

        public static TheoryData<List<string?>, string?> MultipleAuthors => new()
        {
            {["author1"] , "author1" },
            {["author1", "author2" ], "author1, author2"},
            {["author1", "author2", "author3", "author4"], "author1, author2, author3, author4" },
            {["", "author2", "author3", "author4"], "author2, author3, author4" },
            {[null, "author2", "author3", "author4"], "author2, author3, author4" },
            {["", "  ", null], null },
            {[], null },
            {null, null }
        };

        [Fact]
        public void ToResponse_EntityDependence()
        {
            var dto = new IsbnApiBookDto
            {
                Title = "Title",
                Isbn13 = "isbn13",
                Isbn10 = "isbn10",
                Authors = new List<string> { "author1", "author2" },
                Synopsis = "Synopsis",
                Excerpt = "Excerpt",
                Publisher = "Publisher",
                DatePublished = "2004-09-30T00:00:00",
                Pages = 16,
                ImageUrl = "image_url"
            };

            var response = dto.ToResponseIsbn("123");
            Assert.Multiple(() =>
            {
                Assert.Equal("Title", response.Title);
                Assert.Equal("isbn13", response.Isbn);
                Assert.Equal("author1, author2", response.Author);
                Assert.Equal("Publisher", response.Publisher);
                Assert.Equal(new DateOnly(2004, 9, 30), response.PublishDate);
                Assert.Equal(16, response.PageCount);
                Assert.Equal("image_url", response.CoverImageUrl);
            });

        }
     }
}
