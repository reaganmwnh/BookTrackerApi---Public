using BookTracker.DTOs.Responses;
using BookTracker.Exceptions;
using BookTracker.Models.DbModels;
using BookTracker.Services.External;
using BookTracker.Services.Internal;
using System.Globalization;

namespace BookTracker.Mappings
{
    public static class BookMappingExtensions
    {
        /// <summary>
        /// Converts an ISBNDB DTO to a database Book entity.
        /// </summary>
        public static Book ToEntity(this IsbnApiBookDto dto, string fallbackIsbn)
        {
            ArgumentNullException.ThrowIfNull(dto);
            var isbn = !string.IsNullOrWhiteSpace(dto.Isbn13) ? dto.Isbn13 : null;
            if (isbn == null) {
                isbn = !string.IsNullOrWhiteSpace(dto.Isbn10) ? IsbnHelper.ToIsbn13(dto.Isbn10) : fallbackIsbn;
            }
            string authors = "";
            if (dto.Authors != null)
            {
                authors = string.Join(", ", dto.Authors.Where(n => !string.IsNullOrWhiteSpace(n)).Select(n => n.Trim()));
                if (authors.Length > 300)
                {
                    throw new BookInvalidDataException();
                }
            }
                
            return new Book
            {
                Isbn = isbn,

                Title = !string.IsNullOrWhiteSpace(dto.Title) ? dto.Title : "Unknown Title",

                Author = !string.IsNullOrWhiteSpace(authors)
                    ? authors
                    : null,

                Description = dto.Synopsis ?? dto.Excerpt,
                Publisher = dto.Publisher,
                PageCount = dto.Pages,
                CoverImageUrl = dto.ImageUrl,
                PublishDate = ParsePublishDate(dto.DatePublished),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public static Book ToEntity(this BookResponse response)
        {
            ArgumentNullException.ThrowIfNull(response);
           
            return new Book
            {
                Isbn = response.Isbn,

                Title = !string.IsNullOrWhiteSpace(response.Title) ? response.Title : "Unknown Title",

                Author = !string.IsNullOrWhiteSpace(response.Author)
                    ? response.Author
                    : null,

                Description = response.Description,
                Publisher = response.Publisher,
                PageCount = response.PageCount,
                CoverImageUrl = response.CoverImageUrl,
                PublishDate = response.PublishDate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public static BookResponse ToResponseIsbn(this IsbnApiBookDto dto, string fallbackIsbn)
        {
            return dto.ToEntity(fallbackIsbn).ToResponse();
        }

        public static BookResponse ToResponse(this Book book)
        {
            ArgumentNullException.ThrowIfNull(book);

            return new BookResponse
            {
                BookId = book.BookId,
                Isbn = book.Isbn,
                Title = book.Title,
                Author = book.Author,
                Description = book.Description,
                Publisher = book.Publisher,
                PageCount = book.PageCount,
                CoverImageUrl = book.CoverImageUrl,
                PublishDate = book.PublishDate,
            };
        }

        public static BookWithUserReviewResponse ToBookWithUserReviewResponse(this Book book)
        {
            ArgumentNullException.ThrowIfNull(book);

            return new BookWithUserReviewResponse
            {
                BookId = book.BookId,
                Isbn = book.Isbn,
                Title = book.Title,
                Author = book.Author,
                Description = book.Description,
                Publisher = book.Publisher,
                PageSize = book.PageCount,
                CoverImageUrl = book.CoverImageUrl,
                PublishDate = book.PublishDate,
                Reviews = book.Reviews.Select(r => r.ToResponse()).ToList()
            };
        }
        
        private static DateOnly? ParsePublishDate(string? value)
        {
            if (value == null || value.IsWhiteSpace()) return null;
            if (value.Length > 10)
            {
                value = value.Trim().Substring(0, 10);
            }
            string[] formats = { "yyyy-MM-dd", "yyyy-MM", "yyyy" };
            if (DateOnly.TryParseExact(value, formats, CultureInfo.InvariantCulture,
                                   DateTimeStyles.None, out var date))
            {
                return date;
            }
            return null;
        }

    }
}
