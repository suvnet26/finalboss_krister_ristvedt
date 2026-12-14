namespace Internetbank.Core.Services;
using Entities;
using Interfaces;

public class RegUserService : IRegUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHash _passwordHash;
    public RegUserService(IUserRepository userRepository, IPasswordHash passwordHash)
    {
        _userRepository = userRepository;
        _passwordHash = passwordHash;
    }

    public async Task<User> RegisterUserAsync(string ssn, string fName, string lName, string address, string email, string phone, string plainPassword)
    {
        if (string.IsNullOrWhiteSpace(ssn) || string.IsNullOrWhiteSpace(plainPassword))
        {
            throw new ArgumentException("SSN and password are required.");
        }
        var existingUser = await _userRepository.GetUserBySSNAsync(ssn);
        if (existingUser != null)
        {
            throw new InvalidOperationException("A user with this SSN is already registered.");
        }

        var user = new User
        {
            SSN = ssn.Trim(),
            FName = fName.Trim(),
            LName = lName.Trim(),
            Address = address.Trim(),
            Email = email.Trim(),
            PhoneNumber = phone.Trim(),
            Password = _passwordHash.PasswordHashForStorage(plainPassword),
            IsActive = true
        };

        user.Id = await _userRepository.CreateUserAsync(user);
        return user;
    }
}

