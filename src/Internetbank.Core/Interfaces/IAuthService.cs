namespace Internetbank.Core.Interfaces;

public interface IAuthService
{
    string HashPasswordForStorage(string plainTextPassword);
    Task<bool> AuthAsync(string plainTextPassword, string email);
}