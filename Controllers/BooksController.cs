using BookTracker.DTOs.Responses;
using BookTracker.Services.Internal;
using Microsoft.AspNetCore.Mvc;

namespace BookTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        /// <summary>
        /// Returns list of all books stored in the BookTracker database
        /// </summary>
        /// <param name="page">current page number</param>
        /// <param name="pageSize">number of items per page</param>
        [HttpGet("get-all-books")]
        public async Task<ActionResult<PagedResponse<BookResponse>>> GetAllBooks(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            return await _bookService.GetAllBooksAsync(page, pageSize);
        }

        /// <summary>
        /// Returns list of all books on the current user shelf
        /// </summary>
        [HttpGet("get-bookshelf")]
        public async Task<ActionResult<List<BookWithUserReviewResponse>>> GetBookshelf()
        {
            return await _bookService.GetBookshelfAsync();
        }

        /// <summary>
        /// Returns a single book by the ISBN number
        /// </summary>
        /// <param name="isbn">The book's ISBN</param>
        /// <returns>404 not found if book does not exist</returns>
        [HttpGet("get-book-by-isbn/{isbn}")]
        public async Task<ActionResult<BookResponse>> GetBookByIsbn(string isbn)
        {
            var book = await _bookService.GetBookByIsbnAsync(isbn);
            return book;
        }

        /// <summary>
        ///  Returns a single book by the id number
        /// </summary>
        /// <param name="id">The book's ID</param>
        /// <returns>404 not found if book does not exist</returns>
        [HttpGet("get-book-by-id/{id}")]
        public async Task<ActionResult<BookResponse>> GetBookById(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            return book;
        }
    }
}