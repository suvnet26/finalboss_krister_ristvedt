namespace Internetbank.Core.Services;
using Entities;
using Interfaces;

public class BankingService : IBankingService
{
    private readonly IBankAccountRepository _accountRepo;
    private readonly ITransactionRepository _transactionRepo;
    private readonly ICreditCardRepository _creditCardRepo;

    public BankingService(
        IBankAccountRepository accountRepo,
        ITransactionRepository transactionRepo,
        ICreditCardRepository creditCardRepo)
    {
        _accountRepo = accountRepo;
        _transactionRepo = transactionRepo;
        _creditCardRepo = creditCardRepo;
    }

    public Task CancelCreditCardAsync(int userId, int cardId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Transaction>> GetAccountTransactionsAsync(int userId, int accountId)
    {
        throw new NotImplementedException();
    }

    public Task<string> GetAccountTypeNameAsync(int accountTypeId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<AccountType>> GetAvailableAccountTypesAsync()
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<BankAccount>> GetUserAccountsAsync(int userId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<CreditCard>> GetUserCreditCardsAsync(int userId)
    {
        throw new NotImplementedException();
    }

    public Task<CreditCard> IssueCreditCardAsync(int userId, int accountId)
    {
        throw new NotImplementedException();
    }

    public Task<BankAccount> OpenNewAccountAsync(int userId, string accountName, int accountTypeId)
    {
        throw new NotImplementedException();
    }

    public Task TransferMoneyAsync(int userId, string fromAccountNumber, string toAccountNumber, decimal amount, string message, bool isExternal)
    {
        throw new NotImplementedException();
    }
}