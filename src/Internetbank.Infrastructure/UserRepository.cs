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

    public Task<User?> GetUserByEmailAsync(string email)
    {
        throw new NotSupportedException("Not supported");
    }

    public bool IsBoolTrue(bool boolValue)
    {
        throw new NotImplementedException();
    }

    public Task UpdatePasswordHashAsync(int userId, string newHash)
    {
        throw new NotSupportedException("Not supported");
    }
}