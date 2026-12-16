namespace Internetbank.Core.Services;

using Interfaces;
using BCrypt.Net;

public class PasswordHash : IPasswordHash
{
    private const int WorkFactor = 12;

    public string PasswordHashForStorage(string plainTextPassword) => BCrypt.EnhancedHashPassword(plainTextPassword, WorkFactor);
}