using BookTracker.Data;
using BookTracker.Models.DbModels;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Services.Internal
{
    public class TagService : ITagService
    {
        private readonly AppDbContext _context;

        public TagService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Tag>> GetOrCreateTagsAsync(IEnumerable<string> names)
        {
            var cleanedNames = names
                .Select(n => TagNames.Normalize(n))
                .Where(n => n.Length > 0)
                .Distinct()
                .ToList();

            var existing = await _context.Tags
                .Where(t => cleanedNames.Contains(t.Name))
                .ToListAsync();

            var existingNames = existing.Select(t => t.Name).ToHashSet();
            var missingNames = cleanedNames.Where(n => !existingNames.Contains(n)).ToList();

            var newTags = missingNames.Select(n => new Tag { Name = n }).ToList();
            _context.Tags.AddRange(newTags);

            return existing.Concat(newTags).ToList();


        }

        public Task<List<string>> GetAllTagsAsync()
        {
            return _context.Tags
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .Select(t => t.Name).ToListAsync();
        }
    }
}
