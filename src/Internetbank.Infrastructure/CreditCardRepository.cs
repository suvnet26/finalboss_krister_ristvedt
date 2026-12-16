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

    public async Task<int> CreateCardAsync(CreditCard card)
    {
        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        const string executeQuery = """
            INSERT INTO CreditCard (AccountId, UserId, CardNumber, ExpiresAt)
            VALUES (@AccountId, @UserId, @CardNumber, @ExpiresAt);
            SELECT LAST_INSERT_ID();
            """;
        int cardId = await dbConnection.ExecuteScalarAsync<int>(executeQuery, new
        {
            card.AccountId,
            card.UserId,
            card.CardNumber,
            ExpiresAt = card.ExpiresAt.ToString("yyyy-MM-dd")
        });
        card.Id = cardId; //Is this neccessary when I return the cardId of the newly created card only?
        return cardId;
    }

    public async Task<bool> DeleteCardAsync(int cardId, int userId)
    {
        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        int affectedRow = await dbConnection.ExecuteAsync(
            "DELETE FROM CreditCard WHERE Id = @Id AND UserId = @UserId;",
            new { Id = cardId, UserId = userId });
        return affectedRow > 0;
    }

    public IEnumerable<CreditCard> GetAll() => throw new NotImplementedException();
    public CreditCard? GetById(int id) => throw new NotImplementedException();

    public async Task<IEnumerable<CreditCard>> GetCardsByUserIdAsync(int userId)
    {
        using IDbConnection dbConnection = new MySqlConnection(_connectionString);
        const string executeQuery = """
            SELECT Id, AccountId, UserId, CardNumber, ExpiresAt
            FROM CreditCard
            WHERE UserId = @UserId
            ORDER BY Id;
            """;
        return await dbConnection.QueryAsync<CreditCard>(executeQuery, new { UserId = userId });
    }

    public DateTime GetDateTimeValue() => throw new NotImplementedException();
    public decimal GetDecimalValue(int id) => throw new NotImplementedException();
    public string GetStringValue() => throw new NotImplementedException();
    public bool IsBoolTrue(bool boolValue) => throw new NotImplementedException();
}