using FluentAssertions;
using NSubstitute;
using UserDashboard.Application.Interfaces;
using UserDashboard.Application.Services;
using UserDashboard.Domain.Entities;

namespace UserDashboard.Tests;

public class UserServiceTests
{
    private readonly IUserRepository _repository = Substitute.For<IUserRepository>();
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _sut = new UserService(_repository);
    }

    [Fact]
    public void GetAllUsers_ShouldReturnUserDtos()
    {
        var users = new List<User>
        {
            new User
            {
                Id = Guid.NewGuid(),
                FirstName = "Christopher",
                LastName = "Nolan",
                Lastlogin = DateTime.UtcNow.AddHours(-2),
                IsActive  = true
            }
        };
        _repository.GetAll().Returns(users);

        var result = _sut.GetAllUsers().ToList();

        result.Count.Should().Be(1);
        result[0].FullName.Should().Be("Christopher Nolan");
        result[0].IsActive.Should().BeTrue();
    }
}
