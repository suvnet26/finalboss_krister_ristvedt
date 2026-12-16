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

    public Task<IEnumerable<Transaction>> GetTransactionsByAccountIdAsync(int accountId)
    {
        throw new NotImplementedException();
    }

    public bool IsBoolTrue(bool boolValue) => throw new NotImplementedException();

    public Task TransferExternalAsync(int fromAccountId, string externalAccountNumber, decimal amount, string message)
    {
        throw new NotImplementedException();
    }

    public Task TransferInternalAsync(int fromAccountId, int toAccountId, decimal amount, string message)
    {
        throw new NotImplementedException();
    }
}