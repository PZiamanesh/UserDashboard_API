using UserDashboard.Application.Interfaces;
using UserDashboard.Domain.Entities;

namespace UserDashboard.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    public IEnumerable<User> GetAll()
    {
        var mockUsers = new List<User>()
        {
            new User{
                Id = Guid.NewGuid(),
                FirstName = "Martin",
                LastName = "Scorsese",
                Lastlogin = DateTime.Now.AddDays(-1),
                IsActive = true
            },
            new User{
                Id = Guid.NewGuid(),
                FirstName = "Steven",
                LastName = "Spelberg",
                Lastlogin = DateTime.Now.AddDays(-5),
                IsActive = false
            },
            new User{
                Id = Guid.NewGuid(),
                FirstName = "Quentin",
                LastName = "Tarantino",
                Lastlogin = DateTime.Now.AddDays(-2),
                IsActive = true
            }
        };

        return mockUsers;
    }
}
