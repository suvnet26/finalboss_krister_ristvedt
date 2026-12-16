namespace Internetbank.Core.Interfaces;

public interface IPasswordHash
{
    public string PasswordHashForStorage(string plainTextPassword);
}