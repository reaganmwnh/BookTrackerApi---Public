using System.Text.Json.Serialization;

namespace BookTracker.Services.External
{
    public class IsbnSearchResponse
    {
        [JsonPropertyName("total")]
        public int Total { get; set; }

        [JsonPropertyName("books")]
        public List<IsbnApiBookDto> Books { get; set; } = new();
    }
}
