using InvoiceManager.DTO.UserDTO;
using InvoiceManager.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceManager.Controllers;

[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("/api/users/register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        await _userService.RegisterAsync(request);
        return Ok();
    }

    [HttpPost("/api/users/login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var success = await _userService.LoginAsync(request);

        if (!success)
            return Unauthorized();

        return Ok();
    }
}