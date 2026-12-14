namespace Internetbank.Core.Interfaces;

public interface IAuthService
{
    Task<bool> AuthAsync(string plainTextPassword, string email);
}