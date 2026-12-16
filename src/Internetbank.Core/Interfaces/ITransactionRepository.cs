namespace Internetbank.Core.Interfaces;

using Entities;

public interface ITransactionRepository : IRepository<Transaction>
{
    Task TransferInternalAsync(int fromAccountId, int toAccountId, decimal amount, string message);
    Task TransferExternalAsync(int fromAccountId, string externalAccountNumber, decimal amount, string message);
    Task<IEnumerable<Transaction>> GetTransactionsByAccountIdAsync(int accountId);
}