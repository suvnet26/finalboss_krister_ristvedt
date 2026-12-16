namespace Internetbank.Infrastructure;

using System.Data;
using Dapper;
using MySql.Data.MySqlClient;
using Internetbank.Core.Entities;
using Internetbank.Core.Interfaces;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;
    public UserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<int> CreateUserAsync(User user)
    {
        const string executeQuery = @"
            INSERT INTO User (SSN, FName, LName, Address, Email, Phonenumber, Password, IsActive)
            VALUES (@SSN, @FName, @LName, @Address, @Email, @PhoneNumber, @Password, @IsActive);
            SELECT LAST_INSERT_ID();";

        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        try
        {
            return await dbConnection.ExecuteScalarAsync<int>(executeQuery, user);
        }
        catch (MySqlException ex) when (ex.Number == 1062) //The error code mean: Duplicate entry on UNIQUE row
        {
            throw new InvalidOperationException("A user with this SSN already exists.", ex);
            //Also going to add a SSN duplicate check to the RegUserService method RegisterUserAsync to cover more bases
        }
    }

    public async Task<int> CreateUserWithStandardAccountAsync(User user, BankAccount defaultAccount, AccountOwnership ownership)
    {
        const string insertUserSql = @"
            INSERT INTO User (SSN, FName, LName, Address, Email, Phonenumber, Password, IsActive)
            VALUES (@SSN, @FName, @LName, @Address, @Email, @PhoneNumber, @Password, @IsActive);
            SELECT LAST_INSERT_ID();";

        const string insertAccountSql = @"
            INSERT INTO BankAccount (AccountNumber, Name, AccountTypeId, Balance, TransactionLimit, IsActive)
            VALUES (@AccountNumber, @Name, @AccountTypeId, @Balance, @TransactionLimit, @IsActive);
            SELECT LAST_INSERT_ID();";

        const string insertOwnershipSql = @"
            INSERT INTO AccountOwnership (AccountId, UserId, OwnerSlot)
            VALUES (@AccountId, @UserId, @OwnerSlot);";

        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        dbConnection.Open();
        using IDbTransaction transaction = dbConnection.BeginTransaction();

        try
        {
            int newUserId = await dbConnection.ExecuteScalarAsync<int>(insertUserSql, user, transaction: transaction);

            int newAccountId = await dbConnection.ExecuteScalarAsync<int>(insertAccountSql, defaultAccount, transaction: transaction);

            ownership.UserId = newUserId;
            ownership.AccountId = newAccountId;

            await dbConnection.ExecuteAsync(insertOwnershipSql, ownership, transaction: transaction);

            transaction.Commit();

            user.Id = newUserId;
            defaultAccount.Id = newAccountId;
            return newUserId;
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            transaction.Rollback();
            throw new InvalidOperationException("Duplicate SSN or Account Number detected during registration.", ex);
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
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

        return await dbConnection.QuerySingleOrDefaultAsync<User>(executeQuery, new { SSN = ssn });
    }

    public bool IsBoolTrue(bool boolValue)
    {
        throw new NotImplementedException();
    }

    public async Task UpdatePasswordHashAsync(int userId, string newHash)
    {
        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        const string executeQuery = "UPDATE User SET Password = @NewHash WHERE Id = @UserId;";
        await dbConnection.ExecuteAsync(executeQuery, new { NewHash = newHash, UserId = userId });
    }
}