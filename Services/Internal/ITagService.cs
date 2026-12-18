using BookTracker.Models.DbModels;

namespace BookTracker.Services.Internal
{
    public interface ITagService
    {
        Task<List<Tag>> GetOrCreateTagsAsync(IEnumerable<string> names);

        Task<List<string>> GetAllTagsAsync();
    }
}
