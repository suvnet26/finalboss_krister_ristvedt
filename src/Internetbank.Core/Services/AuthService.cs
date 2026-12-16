namespace Internetbank.Core.Services;

using BCrypt.Net;
using Interfaces;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;

    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> AuthAsync(string plainTextPassword, string ssn)
    {
        var user = await _userRepository.GetUserBySSNAsync(ssn);

        if (user == null || !user.IsActive)
        {
            return false;
        }
        return BCrypt.EnhancedVerify(plainTextPassword, user.Password);
    }
}