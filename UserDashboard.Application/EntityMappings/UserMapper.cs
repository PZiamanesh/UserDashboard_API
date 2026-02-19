using UserDashboard.Application.DTOs;
using UserDashboard.Domain.Entities;

namespace UserDashboard.Application.EntityMappings;

public static class UserMapper
{
    public static UserDto ToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            FullName = $"{user.FirstName} {user.LastName}",
            Lastlogin = user.Lastlogin,
            IsActive = user.IsActive
        };
    }

    public static IEnumerable<UserDto> ToDtos(IEnumerable<User> users)
    {
        return users.Select(ToDto);
    }
}