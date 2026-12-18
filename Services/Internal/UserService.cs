using BookTracker.Data;
using BookTracker.DTOs.Requests;
using BookTracker.DTOs.Responses;
using BookTracker.Exceptions;
using BookTracker.Mappings;
using BookTracker.Models.DbModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Services.Internal
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ICurrentUserService _currentUserService;

        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<UserService> _logger;

        public UserService(AppDbContext context, UserManager<IdentityUser> userManager, ICurrentUserService currentUserService, SignInManager<IdentityUser> signInManager, ILogger<UserService> logger)
        {
            _context = context;
            _userManager = userManager;
            _currentUserService = currentUserService;
            _signInManager = signInManager;
            _logger = logger;
        }

        public async Task<AppUserResponse> GetCurrentUserAsync()
        {
            var userId = await _currentUserService.GetCurrentUserIdAsync();
            var user = await _context.AppUsers.AsNoTracking().FirstOrDefaultAsync(x => x.AppUserId == userId);
            if (user == null)
            {
                throw new UserProfileNotFoundException();
            }
            return user.ToResponse();
        }

        public async Task<RegisterUserResult> RegisterUserAsync(RegisterUserRequest request)
        {
            if (await _context.AppUsers.AnyAsync(u => u.Username == request.Username))
                return new RegisterUserResult(null, new Dictionary<string, string[]>
                {
                    ["Username"] = ["That username is taken."]
                });

            await using var transaction = await _context.Database.BeginTransactionAsync();


            var login = new IdentityUser { UserName = request.Username };
            if (request.Email != null)
            {
                login.Email = request.Email;
            }
            var result = await _userManager.CreateAsync(login, request.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors.GroupBy(e => FieldFor(e.Code)).ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray());
                return new RegisterUserResult(null, errors); 
            }
            var user = new AppUser
            {
                Username = request.Username,
                IdentityId = login.Id,
                Settings = new Settings()
            };
            _context.AppUsers.Add(user);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
            return new RegisterUserResult(user.ToResponse(), new());

        }

        public async Task<LoginResult> LoginAsync(LoginUserRequest request)
        {
            _signInManager.AuthenticationScheme = IdentityConstants.BearerScheme;
            var result = await _signInManager.PasswordSignInAsync(
                request.Username, request.Password,
                isPersistent: false, lockoutOnFailure: true);

            if (result.IsLockedOut)
            {
                _logger.LogWarning("login locked out for {Username}", request.Username);
                return LoginResult.LockedOut;
            }
            if (!result.Succeeded)
            {
                return LoginResult.Failed;
            }
            return LoginResult.Succeeded;
        }

        private static string FieldFor(string code)
        {
            if (code.Contains("Password")) return "Password";

            if (code.Contains("UserName")) return "UserName";

            if (code.Contains("Email")) return "Email";

            return "";
        }
    }
}
