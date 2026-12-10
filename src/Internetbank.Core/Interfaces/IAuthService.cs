namespace Internetbank.Core.Interfaces;

public interface IAuthService
{
    string HashPasswordForStorage(string plainTextPassword);
    async Task<bool> AuthAsync(string plainTextPassword, string email);
}