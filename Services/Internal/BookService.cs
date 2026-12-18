using BookTracker.Data;
using BookTracker.DTOs.Responses;
using BookTracker.Exceptions;
using BookTracker.Mappings;
using BookTracker.Models.DbModels;
using BookTracker.Services.External;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Services.Internal
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;
        private readonly IIsbnService _isbnService;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<BookService> _logger;
        public BookService(AppDbContext context, IIsbnService isbnService, ICurrentUserService currentUserService, ILogger<BookService> logger)
        {
            _context = context;
            _isbnService = isbnService;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        public async Task<PagedResponse<BookResponse>> GetAllBooksAsync(int page, int pageSize)
        {
            (page, pageSize) = Pagination.CheckPageDefaults(page, pageSize);
            var query = BooksQuery();

            var booksTotal = await query.CountAsync();
            var books = await query.OrderBy(b => b.Title).ThenBy(b => b.BookId).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResponse<BookResponse> { Items = books.Select(b => b.ToResponse()).ToList(), Page = page, PageSize = pageSize, TotalCount = booksTotal };
        }

        public async Task<List<BookWithUserReviewResponse>> GetBookshelfAsync()
        {
            var currentUserId = await _currentUserService.GetCurrentUserIdAsync();
            var books = await BooksQuery()
                .AsSplitQuery()
            .Where(b => b.Reviews.Any(r => r.AppUserId == currentUserId))
            .Include(b => b.Reviews.Where(r => r.AppUserId == currentUserId))
                .ThenInclude(r => r.ReviewTags)
                    .ThenInclude(rt => rt.Tag)
            .ToListAsync();

            return books.Select(b => b.ToBookWithUserReviewResponse()).ToList();
        }

        public async Task<BookResponse> GetBookByIdAsync(int id)
        {
            var book = await BooksQuery().FirstOrDefaultAsync(b => b.BookId == id);
            if (book == null)
            {
                throw new BookNotFoundException(id);
            }
            return book.ToResponse();

        }

        public async Task<BookResponse> GetBookByIsbnAsync(string isbn)
        {
            var searchIsbn = IsbnHelper.ToIsbn13(IsbnHelper.NormalizeIsbn(isbn));
            var book = await BooksQuery().FirstOrDefaultAsync(b => b.Isbn == searchIsbn);
            if (book == null)
            {
                throw new BookNotFoundException(isbn);
            }
            return book.ToResponse();
        }

        private async Task<BookResponse> AddBookToDbAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book.ToResponse();
        }

        /// <summary>
        /// Imports a book by its ISBN. If the book already exists in the database, it returns the existing book. 
        /// If not, it fetches the book details from the external ISBN service, creates a new book entry in the database,and returns the newly created book.
        /// </summary>
        /// <param name="isbn">Book isbn</param>
        public async Task<(BookResponse book, bool created)> ImportBookFromIsbnAsync(string isbn, CancellationToken cancellationToken = default)
        {
            var searchIsbn = IsbnHelper.ToIsbn13(IsbnHelper.NormalizeIsbn(isbn));
            var existingBook = await _context.Books.FirstOrDefaultAsync(b => b.Isbn == searchIsbn);
            if (existingBook != null)
            {
                return (existingBook.ToResponse(), false);
            }
            var dto = await _isbnService.GetBookByIsbnAsync(searchIsbn, cancellationToken);
            if (dto == null)
            {
                throw new BookNotFoundException(searchIsbn);

            }
            var book = dto.ToEntity(searchIsbn);
            var dbCheck = await _context.Books.FirstOrDefaultAsync(b => b.Isbn == book.Isbn);
            if (dbCheck != null)
            {
                return (dbCheck.ToResponse(), false);
            }
            BookResponse? createdBook = null;
            try
            {
                createdBook = await AddBookToDbAsync(book);
            }
            catch (DbUpdateException)
            {
                _context.ChangeTracker.Clear();
                var recheck = await _context.Books.FirstOrDefaultAsync(b => b.Isbn == book.Isbn);
                if (recheck != null)
                {
                    _logger.LogInformation("Book found in db {isbn}", recheck.Isbn);
                    return (recheck.ToResponse(), false);
                }
                else
                {
                    throw;
                }
            }
            _logger.LogInformation("Book imported from Isbn {Isbn}", createdBook.Isbn);
            return (createdBook, true);
        }

        public async Task<List<BookResponse>> SearchIsbnAsync(string searchTerm, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            var result = await _isbnService.SearchBooksAsync(searchTerm, page, pageSize, cancellationToken);

            return result.Where(b => TryToIsbn(b.Isbn10) || TryToIsbn(b.Isbn13)).Select(b => b.ToResponseIsbn("")).ToList();
        }

        private bool TryToIsbn(string testIsbn)
        {
            if (testIsbn == null) return false;
            try
            {
                IsbnHelper.ToIsbn13(testIsbn);
                return true;
            }
            catch (IsbnInvalidException) { return false; }
        }
        private IQueryable<Book> BooksQuery()
        {
            return _context.Books
               .AsNoTracking();
        }
    }
}