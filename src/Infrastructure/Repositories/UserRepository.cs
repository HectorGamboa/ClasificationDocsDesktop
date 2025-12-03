using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly List<User> _users;

    public UserRepository()
    {
        _users = new List<User>
        {
            new User { Id = 1, Username = "admin", Password = "admin", Role = new Role { Id = 1, Name = "Admin" } },
            new User { Id = 2, Username = "user", Password = "user", Role = new Role { Id = 2, Name = "User" } }
        };
    }

    public Task<User> GetByUsernameAsync(string username)
    {
        return Task.FromResult(_users.FirstOrDefault(u => u.Username == username));
    }

    public Task<IEnumerable<User>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<User>>(_users);
    }
}
