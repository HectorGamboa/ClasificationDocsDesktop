using Application.Interfaces;
using Domain.Entities;

namespace Application.UseCases.Login;

public class LoginUserHandler
{
    private readonly IUserRepository _userRepository;

    public LoginUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> Handle(LoginUserCommand command)
    {
        var user = await _userRepository.GetByUsernameAsync(command.Username);

        if (user == null)
        {
            return false;
        }

        // In a real app, you would use a secure password hashing and comparison library.
        return user.Password == command.Password;
    }
}
