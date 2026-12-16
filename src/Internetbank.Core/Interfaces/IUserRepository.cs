namespace Internetbank.Core.Interfaces;

using Entities;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetUserBySSNAsync(string ssn);
    Task UpdatePasswordHashAsync(int userId, string newHash);
    Task<int> CreateUserAsync(User user); //As an int so that we use 'select last_insert_id' to get back the created Id
    //As a task to stick with my Async theme
    Task<int> CreateUserWithStandardAccountAsync(User user, BankAccount defaultAccount, AccountOwnership ownership);
    //Same for CreateUser, but as a helper method to create a standard personal account and set ownership 
    // when registering a new user
}