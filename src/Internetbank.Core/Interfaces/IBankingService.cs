namespace Internetbank.Core.Interfaces;
using Entities;

public interface IBankingService
{
    //Transfer stuff
    Task TransferMoneyAsync(int userId, string fromAccountNumber, string toAccountNumber, decimal amount, string message, bool isExternal);
    
    //BankAccount stuff
    Task<IEnumerable<BankAccount>> GetUserAccountsAsync(int userId);
    Task<IEnumerable<AccountType>> GetAvailableAccountTypesAsync();
    Task<BankAccount> OpenNewAccountAsync(int userId, string accountName, int accountTypeId);
    Task<string> GetAccountTypeNameAsync(int accountTypeId);

    //Transaction hstory stuff
    Task<IEnumerable<Transaction>> GetAccountTransactionsAsync(int userId, int accountId);

    //CreditCard stuff
    Task<IEnumerable<CreditCard>> GetUserCreditCardsAsync(int userId);
    Task<CreditCard> IssueCreditCardAsync(int userId, int accountId);
    Task CancelCreditCardAsync(int userId, int cardId);
}