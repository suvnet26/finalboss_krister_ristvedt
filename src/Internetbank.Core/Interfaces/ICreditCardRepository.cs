namespace Internetbank.Core.Interfaces;

using Entities;

public interface ICreditCardRepository : IRepository<CreditCard>
{
    Task<IEnumerable<CreditCard>> GetCardsByUserIdAsync(int userId);
    Task<int> CreateCardAsync(CreditCard card);
    Task<bool> DeleteCardAsync(int cardId, int userId);
}