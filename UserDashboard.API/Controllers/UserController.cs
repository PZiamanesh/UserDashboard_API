using Microsoft.AspNetCore.Mvc;
using UserDashboard.Application.DTOs;
using UserDashboard.Application.Interfaces;

namespace UserDashboard.API.Controllers;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    public ActionResult<IEnumerable<UserDto>> GetAllUsers()
    {
        var users = _userService.GetAllUsers();
        return Ok(users);
    }
}
