using AutoMapper;
using InvoiceManager.Data;
using InvoiceManager.DTO.UserDTO;
using InvoiceManager.Models;
using InvoiceManager.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

public class UserService : IUserService
{
    private readonly InvoiceDbContext _context;
    private readonly IMapper _mapper;

    public UserService(InvoiceDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task RegisterAsync(RegisterRequest request)
    {
        var user = _mapper.Map<User>(request);

        user.CreatedAt = DateTimeOffset.UtcNow;
        user.UpdatedAt = DateTimeOffset.UtcNow;

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> LoginAsync(LoginRequest request)
    {
        var user = await _context
                        .Users
                        .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null)
            return false;

        return user.Password == request.Password;
    }

    public async Task UpdateProfileAsync(int userId, UpdateProfileRequest request)
    {
        var user = await _context
                        .Users
                        .FindAsync(userId);

        if (user == null)
            throw new Exception("User not found");

        user.Name = request.Name;
        user.Address = request.Address;
        user.PhoneNumber = request.PhoneNumber;
        user.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordRequest request)
    {
        var user = await _context
                        .Users
                        .FindAsync(userId);

        if (user == null)
            throw new Exception("User not found");

        if (user.Password != request.OldPassword)
            throw new Exception("Wrong password");

        user.Password = request.NewPassword;
        user.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
    }
}