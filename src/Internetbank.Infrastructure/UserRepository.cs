namespace Internetbank.Infrastructure;
using System.Data;
using Dapper;
using MySql.Data.MySqlClient;
using Internetbank.Core.Entities;
using Internetbank.Core.Interfaces;

public class UserAccountRepository : IUserRepository
{
    private readonly string _connectionString;
    public UserAccountRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IEnumerable<User> GetAll()
    {
        throw new NotImplementedException();
    }

    public User? GetById(int id)
    {
        throw new NotImplementedException();
    }

    public DateTime GetDateTimeValue()
    {
        throw new NotImplementedException();
    }

    public decimal GetDecimalValue(int id)
    {
        throw new NotImplementedException();
    }

    public string GetStringValue()
    {
        throw new NotImplementedException();
    }

    public async Task<User?> GetUserBySSNAsync(string ssn)
    {
        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        const string executeQuery = @"
        SELECT Id, SSN, FName, LName, Address, Email, Phonenumber, Password, IsActive
        FROM User 
        WHERE SSN = @SSN;";

        return await dbConnection.QuerySingleOrDefaultAsync<User>(executeQuery, new {SSN = ssn});
    }

    public bool IsBoolTrue(bool boolValue)
    {
        throw new NotImplementedException();
    }

    public Task<User> RegisterUserAsync(string ssn, string fName, string lName, string address, string email, string phone, string plainPassword)
    {
        throw new NotImplementedException();
    }

    public async Task UpdatePasswordHashAsync(int userId, string newHash)
    {
        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        const string executeQuery = "UPDATE User SET Password = @NewHash WHERE Id = @UserId;";
        await dbConnection.ExecuteAsync(executeQuery, new {NewHash = newHash, UserId = userId});
    }
}