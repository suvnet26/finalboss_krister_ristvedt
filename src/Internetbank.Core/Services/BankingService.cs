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

    public async Task CancelCreditCardAsync(int userId, int cardId)
    {
        bool deleted = await _creditCardRepo.DeleteCardAsync(cardId, userId);
        if (!deleted)
            throw new InvalidOperationException("Credit card does not exist, or you are not its owner.");
    }

    public async Task<IEnumerable<Transaction>> GetAccountTransactionsAsync(int userId, int accountId)
    {
        if (!await _accountRepo.UserOwnsAccountAsync(userId, accountId))
            throw new UnauthorizedAccessException("You may not access this account.");

        return await _transactionRepo.GetTransactionsByAccountIdAsync(accountId);
    }

    public Task<string> GetAccountTypeNameAsync(int accountTypeId) => Task.FromResult(_accountRepo.GetAccountTypeByAccountId(accountTypeId));

    public async Task<IEnumerable<AccountType>> GetAvailableAccountTypesAsync() => await _accountRepo.GetAllAccountTypesAsync();

    public async Task<IEnumerable<BankAccount>> GetUserAccountsAsync(int userId) => await _accountRepo.GetAccountsByUserIdAsync(userId);

    public async Task<IEnumerable<CreditCard>> GetUserCreditCardsAsync(int userId) => await _creditCardRepo.GetCardsByUserIdAsync(userId);

    public async Task<CreditCard> IssueCreditCardAsync(int userId, int accountId)
    {
        if (!await _accountRepo.UserOwnsAccountAsync(userId, accountId))
            throw new UnauthorizedAccessException("You can only link a credit card to an account you own.");

        var card = new CreditCard
        {
            UserId = userId,
            AccountId = accountId,
            CardNumber = $"4532{Random.Shared.NextInt64(100_000_000_000, 999_999_999_999)}", //being able to separeate the numbers made this so much easier to read. :D And is the clearing/first numbers correct? Check if you have time
            ExpiresAt = DateTime.Today.AddYears(3) //double-check so we don't try to add hours, minutes and seconds to the database here
        };

        await _creditCardRepo.CreateCardAsync(card);
        return card;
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