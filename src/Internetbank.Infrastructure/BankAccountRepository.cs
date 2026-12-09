namespace Internetbank.Infrastructure;
using System.Data;
using Dapper;
using MySql.Data.MySqlClient;
using Internetbank.Core.Entities;
using Internetbank.Core.Interfaces;

public class BankAccountRepository : IBankAccountRepository
{
    private readonly string _connectionString;
    public BankAccountRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    public IEnumerable<BankAccount> GetAll()
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
        string executeQuery = """
        SELECT * FROM BankAccount;
        """;
        var bankaccounts = dbConnection.Query<BankAccount>(executeQuery);
        return bankaccounts;
        }
    }

    public BankAccount? GetById(int id)
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
            string executeQuery = "SELECT * FROM BankAccount WHERE Id = @Id";
            var singleBankAccount = dbConnection.QueryFirstOrDefault<BankAccount>(executeQuery, new {Id = id});
            return singleBankAccount;
        }
    }

    public DateTime GetDateTimeValue(DateTime dateTimeValue)
    {
        //Not used for BankAccount
        throw new NotSupportedException("Not used for BankAccounts");
    }

    public decimal GetDecimalValue(int id)
    {
        /*
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
        string executeQuery = """
        SELECT Balance FROM BankAccount WHERE ;
        """;
        var accountBalance = dbConnection.ExecuteScalar<decimal>(executeQuery);
        return accountBalance;
        }
        */
        throw new NotSupportedException("Wrong form to be used for BankAccount");
    }
    public BankAccount GetAccountByAccountNumber(string accountNumber)
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
            string executeQuery = "SELECT * FROM BankAccount WHERE AccountNumber = @AccountNumber";
            var singleBankAccount = dbConnection.QueryFirstOrDefault<BankAccount>(executeQuery, new {AccountNumber = accountNumber});
            return singleBankAccount;
        }
    }
    public decimal GetBalanceForAccount(string accountNumber)
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
        string executeQuery = """
        SELECT Balance FROM BankAccount WHERE AccountNumber = @AccountNumber;
        """;
        var accountBalance = dbConnection.QueryFirstOrDefault<decimal>(executeQuery, new {AccountNumber = accountNumber});
        return accountBalance;
        }
    }
    public string GetAccountTypeByAccountId(int id)
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
        string executeQuery = """
        SELECT at.Name FROM AccountType at
        JOIN BankAccount ba ON ba.AccountTypeId = at.Id
        WHERE ba.Id = @Id;
        """;
        var accountType = dbConnection.QueryFirstOrDefault<string>(executeQuery, new {Id = id});
        return accountType;
        }
    }
    public string GetAccountTypeByAccountNumber(string accountNumber)
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
        string executeQuery = """
        SELECT at.Name FROM AccountType at
        JOIN BankAccount ba ON ba.AccountTypeId = at.Id 
        WHERE AccountNumber = @AccountNumber;
        """;
        var accountType = dbConnection.QueryFirstOrDefault<string>(executeQuery, new {AccountNumber = accountNumber});
        return accountType;
        }
    }

    public int GetIntValue(int intValue)
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
        string executeQuery = """
        SELECT TransactionLimit FROM BankAccount;
        """;
        var integerValue = dbConnection.ExecuteScalar<int>(executeQuery);
        return integerValue; 
        // ÄR DENNA OBSOLETE? ELLER FÖR TRANSACTIONLIMIT? KANSKE GÖRA TILL KLASSENS EGEN ISTÄLLET FÖR IREPOSITORY
        }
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