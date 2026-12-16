namespace Internetbank.Infrastructure;
using System.Data;
using Dapper;
using MySql.Data.MySqlClient;
using Internetbank.Core.Entities;
using Internetbank.Core.Interfaces;

public class CreditCardRepository : ICreditCardRepository
{
    private readonly string _connectionString;
    public CreditCardRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public Task<int> CreateCardAsync(CreditCard card) => throw new NotImplementedException();

    public Task<bool> DeleteCardAsync(int cardId, int userId) => throw new NotImplementedException();

    public IEnumerable<CreditCard> GetAll() => throw new NotImplementedException();
    public CreditCard? GetById(int id) => throw new NotImplementedException();

    public Task<IEnumerable<CreditCard>> GetCardsByUserIdAsync(int userId) => throw new NotImplementedException();

    public DateTime GetDateTimeValue() => throw new NotImplementedException();
    public decimal GetDecimalValue(int id) => throw new NotImplementedException();
    public string GetStringValue() => throw new NotImplementedException();
    public bool IsBoolTrue(bool boolValue) => throw new NotImplementedException();
}