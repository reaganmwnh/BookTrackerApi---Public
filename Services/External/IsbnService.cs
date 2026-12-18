using BookTracker.DTOs.Responses;
using BookTracker.Exceptions;
using BookTracker.Mappings;
using BookTracker.Models.DbModels;
using BookTracker.Services.Internal;
using System.Text.Json;

namespace BookTracker.Services.External
{
    public class IsbnService : IIsbnService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<IsbnService> _logger;

        public IsbnService(HttpClient httpClient, ILogger<IsbnService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<IsbnApiBookDto?> GetBookByIsbnAsync(string isbn, CancellationToken cancellationToken = default)
        {
            var response = await SendAsync($"book/{isbn}", cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogDebug("Isbn returned not found");
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("ISBNdb returned {StatusCode} for {Isbn}", (int)response.StatusCode, isbn);
                throw new IsbnServiceUnavailableException();
            }
            IsbnApiResponse? apiResult = null;

            try
            {
                apiResult = await response.Content.ReadFromJsonAsync<IsbnApiResponse>(cancellationToken);
            }
            catch (JsonException ex)
            {

                throw new IsbnServiceUnavailableException(ex);
            }

            return apiResult?.Book;

            
        }

        public async Task<List<IsbnApiBookDto>> SearchBooksAsync(string query, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            (page, pageSize) = Pagination.CheckPageDefaults(page, pageSize);
            if (string.IsNullOrWhiteSpace(query))
            {
                return new List<IsbnApiBookDto>();
            }

            var encodedQuery = Uri.EscapeDataString(query);

            var response = await SendAsync($"books/{encodedQuery}?page={page}&pageSize={pageSize}", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("ISBNdb search failed with {StatusCode} for {Query}", response.StatusCode, query);
                throw new IsbnServiceUnavailableException();
            }
            try
            {
                var searchResult = await response.Content.ReadFromJsonAsync<IsbnSearchResponse>(cancellationToken);
                return searchResult?.Books ?? [];
            }
            catch (JsonException ex)
            {

                throw new IsbnServiceUnavailableException(ex);
            }

        }

        private async Task<HttpResponseMessage> SendAsync(string url, CancellationToken cancellationToken)
        {
            try
            {
                return await _httpClient.GetAsync(url, cancellationToken);
            }
            catch (HttpRequestException)
            {
                throw new IsbnServiceUnavailableException();
            }
            catch (TaskCanceledException)
            {
                throw new IsbnServiceUnavailableException();
            }
        }
    }
}

