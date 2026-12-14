namespace Internetbank.Core.Services;
using BCrypt.Net;
using Interfaces;

public class AuthService
{
    private readonly IUserRepository _userRepository;

    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> AuthAsync(string plainTextPassword, string email)
    {
        var user = await _userRepository.GetUserByEmailAsync(email);

        if (user==null || !user.IsActive)
        {
            return false;
        }
        return BCrypt.EnhancedVerify(plainTextPassword, user.Password);
    }
}