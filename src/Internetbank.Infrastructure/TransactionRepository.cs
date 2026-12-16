namespace Internetbank.Infrastructure;

using System.Data;
using Dapper;
using MySql.Data.MySqlClient;
using Internetbank.Core.Entities;
using Internetbank.Core.Interfaces;

public class TransactionRepository : ITransactionRepository
{
    private readonly string _connectionString;
    public TransactionRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IEnumerable<Transaction> GetAll() => throw new NotImplementedException();

    public Transaction? GetById(int id) => throw new NotImplementedException();

    public DateTime GetDateTimeValue() => throw new NotImplementedException();

    public decimal GetDecimalValue(int id) => throw new NotImplementedException();
    public string GetStringValue() => throw new NotImplementedException();

    public async Task<IEnumerable<Transaction>> GetTransactionsByAccountIdAsync(int accountId)
    {
        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        const string executeQuery = """
            SELECT Id, ToAccountId, FromAccountId, ExternalAccount, Amount, Message, TimeStamp, IsIncoming, BalanceAtTransaction
            FROM Transaction
            WHERE (FromAccountId = @AccountId AND IsIncoming = 0)
               OR (ToAccountId = @AccountId AND IsIncoming = 1)
            ORDER BY TimeStamp DESC, Id DESC;
            """;
        return await dbConnection.QueryAsync<Transaction>(executeQuery, new { AccountId = accountId });
    }

    public bool IsBoolTrue(bool boolValue) => throw new NotImplementedException();

    public async Task TransferExternalAsync(int fromAccountId, string externalAccountNumber, decimal amount, string message)
    {
        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        dbConnection.Open();
        using IDbTransaction transactionX = dbConnection.BeginTransaction();

        try
        {
            var sender = await dbConnection.QuerySingleOrDefaultAsync<BankAccount>(
                "SELECT * FROM BankAccount WHERE Id = @Id FOR UPDATE;",
                new { Id = fromAccountId }, transaction: transactionX);

            if (sender == null || !sender.IsActive)
                throw new InvalidOperationException("The senders account not found, or is inactive.");
            if (amount > sender.TransactionLimit)
                throw new InvalidOperationException($"Amount exceeds your account transaction limit of ({sender.TransactionLimit} SEK).");
            if (sender.Balance < amount)
                throw new InvalidOperationException("Insufficient balance.");

            decimal newSenderBalance = sender.Balance - amount;

            await dbConnection.ExecuteAsync(
                "UPDATE BankAccount SET Balance = @Balance WHERE Id = @Id;",
                new { Balance = newSenderBalance, Id = fromAccountId }, transaction: transactionX);

            const string insertTransactionXSQL = """
                INSERT INTO Transaction (ToAccountId, FromAccountId, ExternalAccount, Amount, Message, TimeStamp, IsIncoming, BalanceAtTransaction)
                VALUES (NULL, @FromAccountId, @ExternalAccount, @Amount, @Message, @TimeStamp, 0, @BalanceAtTransaction);
                """;

            DateTime currentTime = DateTime.Now;

            await dbConnection.ExecuteAsync(insertTransactionXSQL, new
            {
                FromAccountId = fromAccountId,
                ExternalAccount = externalAccountNumber,
                Amount = amount,
                Message = message,
                TimeStamp = currentTime,
                BalanceAtTransaction = newSenderBalance
            }, transaction: transactionX);

            transactionX.Commit();
        }
        catch
        {
            transactionX.Rollback();
            throw;
        }
    }

    public async Task TransferInternalAsync(int fromAccountId, int toAccountId, decimal amount, string message)
    {
        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        dbConnection.Open();
        using IDbTransaction transactionX = dbConnection.BeginTransaction();

        try
        {
            var sender = await dbConnection.QuerySingleOrDefaultAsync<BankAccount>("SELECT * FROM BankAccount WHERE Id = @Id FOR UPDATE;", new { Id = fromAccountId }, transaction: transactionX);

            var receiver = await dbConnection.QuerySingleOrDefaultAsync<BankAccount>("SELECT * FROM BankAccount WHERE Id = @Id FOR UPDATE;", new { Id = toAccountId }, transaction: transactionX);
            //"Locking" down both rows to prevent race conditions and to verify balance and transaction limits

            if (sender == null || !sender.IsActive)
                throw new InvalidOperationException("Sender account not found, or is inactive.");
            if (receiver == null || !receiver.IsActive)
                throw new InvalidOperationException("Recipient account not found, or is inactive.");
            if (amount > sender.TransactionLimit)
                throw new InvalidOperationException($"Amount exceeds your account transaction limit ({sender.TransactionLimit} SEK).");
            if (sender.Balance < amount)
                throw new InvalidOperationException("Insufficient balance.");

            decimal newSenderBalance = sender.Balance - amount;
            decimal newReceiverBalance = receiver.Balance + amount;

            await dbConnection.ExecuteAsync("UPDATE BankAccount SET Balance = @Balance WHERE Id = @Id;", new { Balance = newSenderBalance, Id = fromAccountId }, transaction: transactionX);
            await dbConnection.ExecuteAsync("UPDATE BankAccount SET Balance = @Balance WHERE Id = @Id;", new { Balance = newReceiverBalance, Id = toAccountId }, transaction: transactionX);

            const string insertTransactionXSQL = """
                INSERT INTO Transaction (ToAccountId, FromAccountId, ExternalAccount, Amount, Message, TimeStamp, IsIncoming, BalanceAtTransaction)
                VALUES (@ToAccountId, @FromAccountId, NULL, @Amount, @Message, @TimeStamp, @IsIncoming, @BalanceAtTransaction);
                """;

            DateTime currentTime = DateTime.Now;

            await dbConnection.ExecuteAsync(insertTransactionXSQL, new
            {
                ToAccountId = toAccountId,
                FromAccountId = fromAccountId,
                Amount = amount,
                Message = message,
                TimeStamp = currentTime,
                IsIncoming = false,
                BalanceAtTransaction = newSenderBalance
            }, transaction: transactionX);
            //Inserting the transaction output for the sender

            await dbConnection.ExecuteAsync(insertTransactionXSQL, new
            {
                ToAccountId = toAccountId,
                FromAccountId = fromAccountId,
                Amount = amount,
                Message = message,
                TimeStamp = currentTime,
                IsIncoming = true,
                BalanceAtTransaction = newReceiverBalance
            }, transaction: transactionX);
            //Inserting the transaction input for the receiver

            transactionX.Commit();
        }
        catch
        {
            transactionX.Rollback();
            throw;
        }
    }
}