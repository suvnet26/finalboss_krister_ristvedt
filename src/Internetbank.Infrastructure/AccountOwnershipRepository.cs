namespace Internetbank.Infrastructure;
using System.Data;
using Dapper;
using MySql.Data.MySqlClient;
using Internetbank.Core.Entities;
using Internetbank.Core.Interfaces;

public class AccountOwnershipRepository : IAccountOwnership
{
    private readonly string _connectionString;
    public AccountOwnershipRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    public IEnumerable<AccountOwnership> GetAll()
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
        string executeQuery = """
        SELECT * FROM AccountOwnership;
        """;
        var accountOwnerships = dbConnection.Query<AccountOwnership>(executeQuery);
        return accountOwnerships;
        }
    }

    public AccountOwnership? GetById(int id)
    {
        throw new NotSupportedException("Wrong form to be used for AccountOwnership");
    }

    public DateTime GetDateTimeValue(DateTime dateTimeValue)
    {
        throw new NotSupportedException("Wrong form to be used for AccountOwnership");
    }

    public decimal GetDecimalValue(int id)
    {
        throw new NotSupportedException("Wrong form to be used for AccountOwnership");
    }

    public int GetIntValue(int intValue)
    {
        throw new NotSupportedException("Wrong form to be used for AccountOwnership");
    }

    public string GetStringValue(string textContent)
    {
        throw new NotSupportedException("Wrong form to be used for AccountOwnership");
    }

    public bool IsBoolTrue(bool boolValue)
    {
        throw new NotSupportedException("Wrong form to be used for AccountOwnership");
    }

    public void ShowDateTimeValue(DateTime dateTimeValue)
    {
        throw new NotSupportedException("Wrong form to be used for AccountOwnership");
    }

    public void ShowDecimalValue(decimal decimalValue)
    {
        throw new NotSupportedException("Wrong form to be used for AccountOwnership");
    }

    public void ShowIntValue(int intValue)
    {
        throw new NotSupportedException("Wrong form to be used for AccountOwnership");
    }

    public void ShowStringValue(string textContent)
    {
        throw new NotSupportedException("Wrong form to be used for AccountOwnership");
    }
}