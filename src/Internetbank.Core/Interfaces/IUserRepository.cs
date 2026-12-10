namespace Internetbank.Core.Interfaces;
using Entities;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetUserByEmailAsync(string email);

    Task UpdatePasswordHashAsync(int userId, string newHash);
}