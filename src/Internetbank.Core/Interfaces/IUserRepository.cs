namespace Internetbank.Core.Interfaces;
using Entities;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetUserBySSNAsync(string ssn);

    Task UpdatePasswordHashAsync(int userId, string newHash);

}