namespace Internetbank.Core.Interfaces;
using Entities;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetUserBySSNAsync(string ssn);

    Task UpdatePasswordHashAsync(int userId, string newHash);
    Task<User> RegisterUserAsync(
        string ssn, string fName, string lName, 
        string address, string email, string phone, string plainPassword);
}