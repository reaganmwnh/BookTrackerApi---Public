using BookTracker.Data;
using BookTracker.DTOs.Requests;
using BookTracker.DTOs.Responses;
using Microsoft.EntityFrameworkCore;
using BookTracker.Mappings;
using BookTracker.Exceptions;

namespace BookTracker.Services.Internal
{
    public class SettingsService : ISettingsService
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public SettingsService(AppDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<SettingsResponse> GetCurrentUserSettingsAsync()
        {
            var userId = await _currentUserService.GetCurrentUserIdAsync();
            var settings = await _context.Settings.AsNoTracking().FirstOrDefaultAsync(s => s.AppUserId == userId);
            if (settings == null)
            {
                throw new UserSettingsNotFoundException();
            }
            return settings.ToResponse();
        }
        public async Task<SettingsResponse> UpdateCurrentUserSettingsAsync(UpdateSettingsRequest request)
        {
           var userId = await _currentUserService.GetCurrentUserIdAsync();
            var settings = await _context.Settings.FirstOrDefaultAsync(s => s.AppUserId == userId);
            if (settings == null)
            {
                throw new UserSettingsNotFoundException();
            }
            settings.ApplyTo(request);
            await _context.SaveChangesAsync();
            return settings.ToResponse();
        }
    }
}
