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

    public IEnumerable<Transaction> GetAll()
    {
        throw new NotImplementedException();
    }

    public Transaction? GetById(int id)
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

    public bool IsBoolTrue(bool boolValue)
    {
        throw new NotImplementedException();
    }
}