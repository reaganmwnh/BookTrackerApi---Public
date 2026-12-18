using BookTracker.Data;
using BookTracker.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BookTracker.Services.Internal
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AppDbContext _context;
        private int? _cachedUserId;
        public CurrentUserService(IHttpContextAccessor assessor, AppDbContext appDbContext) {
            _httpContextAccessor = assessor;
            _context = appDbContext;
        }

        public async Task<int> GetCurrentUserIdAsync()
        {
            if(_cachedUserId.HasValue) return _cachedUserId.Value;
            string? identity = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(identity == null)
            {
                throw new UserNotAuthenticatedException();
            }
            var userId = await _context.AppUsers
                                .Where(u => u.IdentityId == identity)
                                .Select(u => u.AppUserId)
                                .FirstOrDefaultAsync();
            if(userId == 0)
            {
                throw new UserProfileNotFoundException();
            }
            else
            {
                _cachedUserId = userId;
            }
            return userId;
        }

    }

}
