using UserDashboard.Domain.Entities;

namespace UserDashboard.Application.Interfaces;

public interface IUserRepository
{
    IEnumerable<User> GetAll();
}
