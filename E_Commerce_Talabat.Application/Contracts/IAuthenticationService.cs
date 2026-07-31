using E_Commerce_Talabat.Application.Common;
using E_Commerce_Talabat.Application.Dtos.Identity;

namespace E_Commerce_Talabat.Application.Contracts
{
    public interface IAuthenticationService
    {
        //LoginDto  ===>Result<UserDto>
        Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default);

        Task<Result<UserDto>>RegisterAsync(RegisterDto registerDto, CancellationToken ct = default);
        Task<Result<bool>>CheckEmailExistsAsync(string email, CancellationToken ct = default);
        Task<Result<UserDto>> GetCurrentUserAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>>GetUserAddressAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> UpSertUserAddressAsync(string email, AddressDto address, CancellationToken ct = default);

    }
}
