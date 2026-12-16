namespace Internetbank.Core.Interfaces;

using Entities;

public interface IBankAccountRepository : IRepository<BankAccount>
{
    BankAccount GetAccountByAccountNumber(string accountNumber);
    decimal GetBalanceForAccount(string accountNumber);
    string GetAccountTypeByAccountId(int id);
    string GetAccountTypeByAccountNumber(string accountNumber);
    int GetTransactionLimitByAccountNumber(string accountNumber);
    Task<IEnumerable<BankAccount>> GetAccountsByUserIdAsync(int userId);
    Task<BankAccount?> GetAccountByAccountNumberAsync(string accountNumber);
    Task<int> CreateAccountWithOwnershipAsync(BankAccount account, AccountOwnership ownership);
    Task<IEnumerable<AccountType>> GetAllAccountTypesAsync();
    Task<bool> UserOwnsAccountAsync(int userId, int accountId);
    Task<bool> UserIsPrimaryAccountOwnerAsync(int userId, int accountId);
}