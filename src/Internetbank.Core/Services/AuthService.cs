namespace Internetbank.Core.Services;
using BCrypt.Net;
using Interfaces;

public class AuthService
{
    private readonly IUserRepository _userRepository;
    private const int WorkFactor = 12;

    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public string HashPasswordForStorage(string plainTextPassword) => BCrypt.EnhancedHashPassword(plainTextPassword, WorkFactor);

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