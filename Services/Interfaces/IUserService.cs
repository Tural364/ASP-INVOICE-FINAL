using InvoiceManager.DTO.UserDTO;

namespace InvoiceManager.Services.Interfaces;

public interface IUserService
{
    Task RegisterAsync(RegisterRequest request);
    Task<bool> LoginAsync(LoginRequest request);
    Task UpdateProfileAsync(int userId, UpdateProfileRequest request);
    Task ChangePasswordAsync(int userId, ChangePasswordRequest request);
}