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
            var singleBankAccount = dbConnection.QueryFirstOrDefault<BankAccount>(executeQuery, new { Id = id });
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
            var singleBankAccount = dbConnection.QueryFirstOrDefault<BankAccount>(executeQuery, new { AccountNumber = accountNumber });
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
            var accountBalance = dbConnection.QueryFirstOrDefault<decimal>(executeQuery, new { AccountNumber = accountNumber });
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
            var accountType = dbConnection.QueryFirstOrDefault<string>(executeQuery, new { Id = id });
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
            var accountType = dbConnection.QueryFirstOrDefault<string>(executeQuery, new { AccountNumber = accountNumber });
            return accountType;
        }
    }

    public int GetTransactionLimitByAccountNumber(string accountNumber)
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
            string executeQuery = """
        SELECT TransactionLimit FROM BankAccount
        WHERE AccountNumber = @AccountNumber;
        """;
            var transactionLimit = dbConnection.ExecuteScalar<int>(executeQuery, new { AccountNumber = accountNumber });
            return transactionLimit;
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

    public string GetStringValue()
    {
        throw new NotImplementedException();
    }

    public DateTime GetDateTimeValue()
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<BankAccount>> GetAccountsByUserIdAsync(int userId)
    {
        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        const string executeQuery = """
            SELECT ba.* FROM BankAccount ba
            JOIN AccountOwnership ao ON ba.Id = ao.AccountId
            WHERE ao.UserId = @UserId AND ba.IsActive = 1
            ORDER BY ba.Id;
            """;
        return await dbConnection.QueryAsync<BankAccount>(executeQuery, new { UserId = userId });
    }

    public async Task<BankAccount?> GetAccountByAccountNumberAsync(string accountNumber)
    {
        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        return await dbConnection.QueryFirstOrDefaultAsync<BankAccount>("SELECT * FROM BankAccount WHERE AccountNumber = @AccountNumber AND IsActive = 1;", new { AccountNumber = accountNumber });
    }

    public async Task<int> CreateAccountWithOwnershipAsync(BankAccount account, AccountOwnership ownership)
    {
        const string insertAccountSQL = """
            INSERT INTO BankAccount (AccountNumber, Name, AccountTypeId, Balance, TransactionLimit, IsActive)
            VALUES (@AccountNumber, @Name, @AccountTypeId, @Balance, @TransactionLimit, @IsActive);
            SELECT LAST_INSERT_ID();
            """;

        const string insertOwnershipSQL = """
            INSERT INTO AccountOwnership (AccountId, UserId, OwnerSlot)
            VALUES (@AccountId, @UserId, @OwnerSlot);
            """;

        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        dbConnection.Open();
        using IDbTransaction transaction = dbConnection.BeginTransaction();

        try
        {
            int newAccountId = await dbConnection.ExecuteScalarAsync<int>(insertAccountSQL, account, transaction: transaction);
            ownership.AccountId = newAccountId;

            await dbConnection.ExecuteAsync(insertOwnershipSQL, ownership, transaction: transaction);
            transaction.Commit();

            account.Id = newAccountId;
            return newAccountId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<IEnumerable<AccountType>> GetAllAccountTypesAsync()
    {
        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        return await dbConnection.QueryAsync<AccountType>("SELECT Id, Name, TransactionLimit, InterestRate FROM AccountType ORDER BY Id;");
    }

    public async Task<bool> UserOwnsAccountAsync(int userId, int accountId)
    {
        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        const string executeQuery = "SELECT COUNT(1) FROM AccountOwnership WHERE UserId = @UserId AND AccountId = @AccountId;";
        return await dbConnection.ExecuteScalarAsync<int>(executeQuery, new { UserId = userId, AccountId = accountId }) > 0;
    }
    public async Task<bool> UserIsPrimaryAccountOwnerAsync(int userId, int accountId)
    {
        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        const string executeQuery = "SELECT COUNT(1) FROM AccountOwnership WHERE UserId = @UserId AND AccountId = @AccountId AND OwnerSlot = 1;";
        return await dbConnection.ExecuteScalarAsync<int>(executeQuery, new { UserId = userId, AccountId = accountId }) == 1;
    }
}