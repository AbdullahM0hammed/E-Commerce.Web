using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.DTOs.IdentityDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.Presentation.Controllers
{
    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        // Login
        // POST : baseUrl/api/Authentication/Login
        [HttpPost(template: "Login")]
        public async Task<ActionResult<UserDTO>> Login(LoginDTO loginDTO)
        {
            var Result = await _authenticationService.LoginAsync(loginDTO);
            return HandleResult(result: Result);
        }

        // Register
        // POST : BaseUrl/api/Authentication/Register
        [HttpPost(template: "Register")]
        public async Task<ActionResult<UserDTO>> Register(RegisterDTO registerDTO)
        {
            var Result = await _authenticationService.RegisterAsync(registerDTO);
            return HandleResult(result: Result);
        }

        // GET: BaseUrl/api/Account/emailExists
        [HttpGet(template: "emailExists")]
        public async Task<ActionResult<bool>> CheckEmail(string Email)
        {
            var Result = await _authenticationService.CheckEmailAsync(email: Email);
            return Ok(value: Result);
        }

        // GET: BaseUrl/api/Account/CurrentUser
        [Authorize]
        [HttpGet(template: "CurrentUser")]
        public async Task<ActionResult<UserDTO>> GetCurrentUser()
        {
            var Email = User.FindFirstValue(claimType: ClaimTypes.Email)!;
            var Result = await _authenticationService.GetUserByEmailAsync(email: Email);
            return HandleResult(result: Result);
        }
    }
}