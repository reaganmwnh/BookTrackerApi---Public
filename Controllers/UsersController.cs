using Microsoft.AspNetCore.Mvc;
using BookTracker.Services.Internal;
using BookTracker.DTOs.Requests;
using BookTracker.DTOs.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace BookTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Returns the current user stored in the BookTracker database
        /// </summary>
        /// <returns>403 if user not found</returns>
        [HttpGet("get-current-user")]
        public async Task<ActionResult<AppUserResponse>> GetCurrentUser()
        {
            var user = await _userService.GetCurrentUserAsync();
            return user;
        }

        /// <summary>
        /// Creates a new user in the BookTracker database
        /// </summary>
        /// <param name="request">New user request</param>
        /// <returns>400 bad request when username taken or password is weak</returns>
        [AllowAnonymous]
        [HttpPost("register-user")]
        public async Task<ActionResult<AppUserResponse>> RegisterUser(RegisterUserRequest request)
        {
            var result = await _userService.RegisterUserAsync(request);

            if (!result.Succeeded)
            {
                foreach (var (field, messages) in result.Errors)
                    foreach (var message in messages)
                        ModelState.AddModelError(field, message);

                return ValidationProblem(ModelState);
            }
            return CreatedAtAction(nameof(GetCurrentUser), result.User);
        }

        /// <summary>
        /// Login a user using their username and password
        /// </summary>
        /// <param name="request">Login App User Request</param>
        /// <returns>429 if too many attempts, 401 if unauthorized</returns>
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginUserRequest request)
        {

            var result = await _userService.LoginAsync(request);
            if (result == LoginResult.LockedOut) return Problem(statusCode: 429, title: "Too many attempts");
            if (result == LoginResult.Failed) return Unauthorized();

            return new EmptyResult();
        }
    }
}
