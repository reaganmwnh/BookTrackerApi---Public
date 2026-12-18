using BookTracker.DTOs.Responses;
using BookTracker.Services.Internal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BookTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IsbnController : ControllerBase
    {
        private readonly IBookService _bookService;

        public IsbnController(IBookService bookService)
        {
            _bookService = bookService;
        }

        /// <summary>
        /// Adds a shared book to the catalog from ISBNdb or returns existing one
        /// </summary>
        /// <param name="isbn">Book's ISBN</param>
        /// <returns>201 new book created. 200 book found in db. 404 if book is not found</returns>
        [HttpPost("import-book-from-isbn/{isbn}")]
        [EnableRateLimiting("isbndb")]
        public async Task<ActionResult<BookResponse>> ImportBookFromIsbn(string isbn, CancellationToken cancellationToken)
        {
            var (book, created) = await _bookService.ImportBookFromIsbnAsync(isbn, cancellationToken);
       
            if (!created)
            {
                return Ok(book);
            }

            return CreatedAtAction(
                actionName: nameof(BooksController.GetBookByIsbn),
                controllerName: nameof(BooksController).Replace("Controller", ""),
                routeValues: new { isbn = book.Isbn },
                value: book
            );
        }

        /// <summary>
        /// Returns list of books from ISBN Database. Does not add books to application db
        /// </summary>
        /// <param name="search">Search term</param>
        /// <param name="page">Current page number</param>
        /// <param name="pageSize">Number of books per page</param>
        /// <returns>400 on an empty search</returns>
        [HttpGet("search-books")]
        [EnableRateLimiting("isbndb")]
        public async Task<ActionResult<List<BookResponse>>> SearchBooks(
            [FromQuery] string search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return Problem(detail:"Search query cannot be empty.", statusCode: 400);
            }

            var results = await _bookService.SearchIsbnAsync(search, page, pageSize, cancellationToken);
            return Ok(results);
        }
    }
}
