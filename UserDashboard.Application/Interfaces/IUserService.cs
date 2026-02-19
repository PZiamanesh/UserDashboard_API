using UserDashboard.Application.DTOs;

namespace UserDashboard.Application.Interfaces;

public interface IUserService
{
    IEnumerable<UserDto> GetAllUsers();
}
