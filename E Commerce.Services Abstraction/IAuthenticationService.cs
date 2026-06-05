using E_Commerce.Shared.Common;
using E_Commerce.Shared.DTOs.IdentityDTOs;
using E_Commerce.Shared.DTOs.OrderDTOs;

namespace E_Commerce.Services_Abstraction
{
    public interface IAuthenticationService
    {
        // Login
        // email , Password => Token , DisplayName , Email
        Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO);

        // Register
        // Email , Password , UserName , DisplayName , PhoneNumber => Token , DisplayName , Email
        Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO);
        Task<bool> CheckEmailAsync(string email);
        Task<Result<UserDTO>> GetUserByEmailAsync(string email);

        // Get Address
        Task<AddressDTO> GetUserAddressAsync(string userEmail);

        // Update Address
        Task<AddressDTO> UpdateUserAddressAsync(string userEmail, AddressDTO addressDto);
    }
}
