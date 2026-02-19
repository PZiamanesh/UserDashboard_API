using UserDashboard.Application.DTOs;
using UserDashboard.Application.EntityMappings;
using UserDashboard.Application.Interfaces;

namespace UserDashboard.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public IEnumerable<UserDto> GetAllUsers()
    {
        var users = _userRepository.GetAll();
        return UserMapper.ToDtos(users);
    }
}
