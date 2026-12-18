using BookTracker.DTOs.Responses;
using BookTracker.Mappings;
using BookTracker.Models.DbModels;
using BookTracker.Services.External;

namespace BookTracker.Tests.Fakes
{
    public class FakeIsbnService : IIsbnService
    {

        public IsbnApiBookDto? Book { get; set; } = null;
        public Exception Exception { get; set; } = null;

        public Action? OnLookup { get; set; }

        public string? LastIsbn = null;
        public int Calls = 0;

        public async Task<IsbnApiBookDto?> GetBookByIsbnAsync(string isbn, CancellationToken cancellationToken = default)
        {
            Calls++;
            LastIsbn = isbn;
            if (Exception != null)
            {
                throw Exception;
            }
            OnLookup?.Invoke();
            if(Book == null)
            {
                return null;
            }
            return Book;
        }

        public Task<List<IsbnApiBookDto>> SearchBooksAsync(string query, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new List<IsbnApiBookDto>());
        }
        
        public void Reset()
        {
            Book = null;
            Exception = null;
            Calls = 0;
            LastIsbn = null;
            OnLookup = null;
        }
    }
}
