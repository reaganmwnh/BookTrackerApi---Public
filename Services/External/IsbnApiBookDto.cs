using System.Text.Json.Serialization;

namespace BookTracker.Services.External
{
    public class IsbnApiBookDto
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("isbn13")]
        public string? Isbn13 { get; set; }

        [JsonPropertyName("isbn10")]
        public string? Isbn10 { get; set; }

        [JsonPropertyName("authors")]
        public List<string>? Authors { get; set; }

        [JsonPropertyName("synopsis")]
        public string? Synopsis { get; set; }

        [JsonPropertyName("excerpt")]
        public string? Excerpt { get; set; }

        [JsonPropertyName("publisher")]
        public string? Publisher { get; set; }

        [JsonPropertyName("date_published")]
        public string? DatePublished { get; set; }

        [JsonPropertyName("pages")]
        public int? Pages { get; set; }

        [JsonPropertyName("image")]
        public string? ImageUrl { get; set; }
    }
}
