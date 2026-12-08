namespace Internetbank.Infrastructure;
using System.Data;
using Dapper;
using MySql.Data.MySqlClient;
using Internetbank.Core.Entities;
using Internetbank.Core.Interfaces;

public class UserAccountRepository : IUserAccountRepository
{
    private readonly string _connectionString;
    public UserAccountRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    public IEnumerable<UserAccount> GetAll()
    {
        throw new NotImplementedException();
    }

    public UserAccount? GetById(int id)
    {
        throw new NotImplementedException();
    }

    public DateTime GetDateTimeValue(DateTime dateTimeValue)
    {
        throw new NotImplementedException();
    }

    public decimal GetDecimalValue(decimal decimalValue)
    {
        throw new NotImplementedException();
    }

    public int GetIntValue(int intValue)
    {
        throw new NotImplementedException();
    }

    public string GetStringValue(string textContent)
    {
        throw new NotImplementedException();
    }

    public bool IsBoolTrue(bool boolValue)
    {
        throw new NotImplementedException();
    }

    public void ShowDateTimeValue(DateTime dateTimeValue)
    {
        throw new NotImplementedException();
    }

    public void ShowDecimalValue(decimal decimalValue)
    {
        throw new NotImplementedException();
    }

    public void ShowIntValue(int intValue)
    {
        throw new NotImplementedException();
    }

    public void ShowStringValue(string textContent)
    {
        throw new NotImplementedException();
    }
}