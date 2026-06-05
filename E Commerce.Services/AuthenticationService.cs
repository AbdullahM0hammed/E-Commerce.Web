using AutoMapper;
using E_Commerce.Domain.Entities.IdentityModule;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.Common;
using E_Commerce.Shared.DTOs.IdentityDTOs;
using E_Commerce.Shared.DTOs.OrderDTOs;
using Jose;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace E_Commerce.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IOptions<JwtOptions> _options;

        public AuthenticationService(
         UserManager<ApplicationUser> userManager,
         IConfiguration configuration,
         IOptions<JwtOptions> options,
         IMapper mapper)
        {
            _userManager = userManager;
            _configuration = configuration;
            _options = options;
            _mapper = mapper;
        }

        public async Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO)
        {
            var User = await _userManager.FindByEmailAsync(loginDTO.Email);
            if (User is null)
                return Error.InvalidCredentials( "User.InvalidCredentials");

            var IsPasswordValid = await _userManager.CheckPasswordAsync( User, loginDTO.Password);
            if (!IsPasswordValid)
                return Error.InvalidCredentials( "User.InvalidCredentials");
            var Token = await CreateTokenAsync(User);
            return new UserDTO( User.Email!, User.DisplayName, Token);
        }

        public async Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO)
        {
            var User = new ApplicationUser()
            {
                Email = registerDTO.Email,
                DisplayName = registerDTO.DisplayName,
                PhoneNumber = registerDTO.PhoneNumber,
                UserName = registerDTO.UserName
            };

            var IdentityResult = await _userManager.CreateAsync(User,registerDTO.Password);

            if (IdentityResult.Succeeded)
            {
                var Token = await CreateTokenAsync(User);
                return new UserDTO(User.Email!, User.DisplayName, Token);
            }

            return IdentityResult.Errors.Select( E => Error.Validation(E.Code, E.Description)).ToList();
        }

        public async Task<bool> CheckEmailAsync(string email)
        {
            var User = await _userManager.FindByEmailAsync(email);
            return User != null;
        }

        public async Task<Result<UserDTO>> GetUserByEmailAsync(string email)
        {
            var User = await _userManager.FindByEmailAsync(email);

            if (User is null)
                return Error.NotFound(
                    Code: "User.NotFound",
                    Description: $"No User With Email {email} was Found");

            return new UserDTO(User.Email!, User.DisplayName, Token: await CreateTokenAsync(user: User));
        }

        public async Task<AddressDTO> GetUserAddressAsync(string userEmail)
        {
            var User = await _userManager.FindByEmailAsync(userEmail);
            return _mapper.Map<AddressDTO>(source: User!.Address);
        }

        public async Task<AddressDTO> UpdateUserAddressAsync(string userEmail, AddressDTO addressDto)
        {
            var User = await _userManager.FindByEmailAsync(userEmail);

            User!.Address = _mapper.Map<Address>(source: addressDto);

            await _userManager.UpdateAsync(User);

            return _mapper.Map<AddressDTO>(source: User.Address);
        }

        private async Task<string> CreateTokenAsync(ApplicationUser user)
        {
            // Token [Issuer , Audience , Claims , Expires , SigningCredentials]

            var Claims = new List<Claim>()
    {
        new Claim( JwtRegisteredClaimNames.Email,  user.Email!),
        new Claim(JwtRegisteredClaimNames.Name,  user.UserName!),
    };

            var Roles = await _userManager.GetRolesAsync(user);
            foreach (var role in Roles)
            {
                Claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var SecretKey = _configuration[ "JWTOptions:SecretKey"];
            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(s: SecretKey!));
            var Cred = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);

            var Token = new JwtSecurityToken(
                _configuration["JWTOptions:Issuer"],
                _configuration["JWTOptions:Audience"],
                expires: DateTime.UtcNow.AddHours(1),
                claims: Claims,
                signingCredentials: Cred);

            return new JwtSecurityTokenHandler().WriteToken(Token);
        }
    }
}
