namespace Unittests;

using Internetbank.Core.Entities;
using Internetbank.Core.Interfaces;
using Internetbank.Core.Services;

public class BankingServiceTests
{
    private readonly InMemoryAccountRepo _accountRepo;
    private readonly InMemoryTransactionRepo _txRepo;
    private readonly InMemoryCardRepo _cardRepo;
    private readonly BankingService _service;

    public BankingServiceTests()
    {
        _accountRepo = new InMemoryAccountRepo();
        _txRepo = new InMemoryTransactionRepo(_accountRepo);
        _cardRepo = new InMemoryCardRepo();

        _accountRepo.AccountTypes.Add(new AccountType { Id = 1, Name = "Personal Account", TransactionLimit = 25000, InterestRate = 0.5m });
        _accountRepo.AccountTypes.Add(new AccountType { Id = 2, Name = "Savings Account", TransactionLimit = 50000, InterestRate = 3.0m });

        _accountRepo.Accounts.Add(new BankAccount { Id = 10, AccountNumber = "1111111111", Name = "Main", AccountTypeId = 1, Balance = 1000m, TransactionLimit = 25000, IsActive = true });
        _accountRepo.Accounts.Add(new BankAccount { Id = 20, AccountNumber = "2222222222", Name = "Friend", AccountTypeId = 1, Balance = 500m, TransactionLimit = 25000, IsActive = true });

        _accountRepo.Ownerships.Add(new AccountOwnership { UserId = 1, AccountId = 10, OwnerSlot = 1 });
        _accountRepo.Ownerships.Add(new AccountOwnership { UserId = 2, AccountId = 20, OwnerSlot = 1 });

        _service = new BankingService(_accountRepo, _txRepo, _cardRepo);
    }

    [Fact]
    public async Task TransferMoneyAsync_ValidInternalTransfer_UpdatesBalancesAndRecordsTransactions()
    {
        // Arrange
        int senderUserId = 1;
        string fromAccount = "1111111111";
        string toAccount = "2222222222";
        decimal transferAmount = 250m;

        // Act
        await _service.TransferMoneyAsync(senderUserId, fromAccount, toAccount, transferAmount, "Lunch", isExternal: false);

        // Assert
        Assert.Equal(750m, _accountRepo.Accounts.First(a => a.Id == 10).Balance);
        Assert.Equal(750m, _accountRepo.Accounts.First(a => a.Id == 20).Balance);
        Assert.Equal(2, _txRepo.Transactions.Count);
    }

    [Fact]
    public async Task TransferMoneyAsync_ValidExternalTransfer_DeductsSenderBalance()
    {
        // Arrange
        int senderUserId = 1;
        string fromAccount = "1111111111";
        string externalAccount = "9999-88887777";
        decimal transferAmount = 100m;

        // Act
        await _service.TransferMoneyAsync(senderUserId, fromAccount, externalAccount, transferAmount, "Rent", isExternal: true);

        // Assert
        Assert.Equal(900m, _accountRepo.Accounts.First(a => a.Id == 10).Balance);
        Assert.Single(_txRepo.Transactions);
        Assert.Equal(externalAccount, _txRepo.Transactions[0].ExternalAccount);
    }

    [Fact]
    public async Task TransferMoneyAsync_ZeroAmount_ThrowsArgumentException()
    {
        // Arrange
        int senderUserId = 1;

        // Act
        Func<Task> act = () => _service.TransferMoneyAsync(senderUserId, "1111111111", "2222222222", 0m, "Zero", false);

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(act);
    }

    [Fact]
    public async Task TransferMoneyAsync_UnownedSourceAccount_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        int unauthorizedUserId = 1;
        string otherUsersAccount = "2222222222";

        // Act
        Func<Task> act = () => _service.TransferMoneyAsync(unauthorizedUserId, otherUsersAccount, "1111111111", 50m, "Steal", false);

        // Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(act);
    }

    [Fact]
    public async Task TransferMoneyAsync_SameSourceAndDestinationAccount_ThrowsInvalidOperationException()
    {
        // Arrange
        int userId = 1;
        string sameAccount = "1111111111";

        // Act
        Func<Task> act = () => _service.TransferMoneyAsync(userId, sameAccount, sameAccount, 50m, "Self", false);

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(act);
    }

    [Fact]
    public async Task OpenNewAccountAsync_ValidAccountType_CreatesAccountAndLinksOwnership()
    {
        // Arrange
        int userId = 1;
        string accountName = "Holiday Fund";
        int savingsTypeId = 2;

        // Act
        var created = await _service.OpenNewAccountAsync(userId, accountName, savingsTypeId);

        // Assert
        Assert.Equal(accountName, created.Name);
        Assert.Equal(50000, created.TransactionLimit);
        Assert.Equal(10, created.AccountNumber.Length);
        Assert.True(await _accountRepo.UserOwnsAccountAsync(userId, created.Id!.Value));
    }

    [Fact]
    public async Task GetAccountTransactionsAsync_UnauthorizedUser_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        int unauthorizedUserId = 1;
        int otherUsersAccountId = 20;

        // Act
        Func<Task> act = () => _service.GetAccountTransactionsAsync(unauthorizedUserId, otherUsersAccountId);

        // Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(act);
    }

    [Fact]
    public async Task IssueCreditCardAsync_OwnedAccount_CreatesValidCard()
    {
        // Arrange
        int userId = 1;
        int ownedAccountId = 10;

        // Act
        var card = await _service.IssueCreditCardAsync(userId, ownedAccountId);
        var userCards = await _service.GetUserCreditCardsAsync(userId);

        // Assert
        Assert.StartsWith("4532", card.CardNumber);
        Assert.Equal(16, card.CardNumber.Length);
        Assert.Single(userCards);
    }

    [Fact]
    public async Task CancelCreditCardAsync_ExistingUserCard_RemovesCard()
    {
        // Arrange
        int userId = 1;
        var card = await _service.IssueCreditCardAsync(userId, 10);

        // Act
        await _service.CancelCreditCardAsync(userId, card.Id);
        var remainingCards = await _service.GetUserCreditCardsAsync(userId);

        // Assert
        Assert.Empty(remainingCards);
    }

    [Fact]
    public async Task IssueCreditCardAsync_UnownedAccount_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        int unauthorizedUserId = 1;
        int unownedAccountId = 20;

        // Act
        Func<Task> act = () => _service.IssueCreditCardAsync(unauthorizedUserId, unownedAccountId);

        // Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(act);
    }

    private class InMemoryAccountRepo : IBankAccountRepository
    {
        public List<BankAccount> Accounts { get; } = new();
        public List<AccountOwnership> Ownerships { get; } = new();
        public List<AccountType> AccountTypes { get; } = new();

        public Task<IEnumerable<BankAccount>> GetAccountsByUserIdAsync(int userId)
        {
            var ids = Ownerships.Where(o => o.UserId == userId).Select(o => o.AccountId).ToHashSet();
            return Task.FromResult(Accounts.Where(a => a.Id.HasValue && ids.Contains(a.Id.Value) && a.IsActive));
        }

        public Task<BankAccount?> GetAccountByAccountNumberAsync(string accountNumber)
            => Task.FromResult(Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber && a.IsActive));

        public Task<bool> UserOwnsAccountAsync(int userId, int accountId)
            => Task.FromResult(Ownerships.Any(o => o.UserId == userId && o.AccountId == accountId));

        public Task<int> CreateAccountWithOwnershipAsync(BankAccount account, AccountOwnership ownership)
        {
            account.Id = Accounts.Max(a => a.Id ?? 0) + 1;
            Accounts.Add(account);
            ownership.AccountId = account.Id.Value;
            Ownerships.Add(ownership);
            return Task.FromResult(account.Id.Value);
        }

        public Task<IEnumerable<AccountType>> GetAllAccountTypesAsync()
            => Task.FromResult<IEnumerable<AccountType>>(AccountTypes);

        public BankAccount GetAccountByAccountNumber(string accountNumber) => Accounts.First(a => a.AccountNumber == accountNumber);
        public decimal GetBalanceForAccount(string accountNumber) => GetAccountByAccountNumber(accountNumber).Balance;
        public string GetAccountTypeByAccountId(int id) => AccountTypes.FirstOrDefault(t => t.Id == id)?.Name ?? "Unknown";
        public string GetAccountTypeByAccountNumber(string accountNumber) => "Unknown";
        public int GetTransactionLimitByAccountNumber(string accountNumber) => GetAccountByAccountNumber(accountNumber).TransactionLimit;
        public IEnumerable<BankAccount> GetAll() => Accounts;
        public BankAccount? GetById(int id) => Accounts.FirstOrDefault(a => a.Id == id);
        public string GetStringValue() => string.Empty;
        public decimal GetDecimalValue(int id) => 0m;
        public DateTime GetDateTimeValue() => DateTime.Now;
        public bool IsBoolTrue(bool boolValue) => boolValue;

        public Task<bool> UserIsPrimaryAccountOwnerAsync(int userId, int accountId)
        {
            throw new NotImplementedException();
        }
    }

    private class InMemoryTransactionRepo : ITransactionRepository
    {
        public List<Transaction> Transactions { get; } = new();
        private readonly InMemoryAccountRepo _accounts;

        public InMemoryTransactionRepo(InMemoryAccountRepo accounts)
        {
            _accounts = accounts;
        }

        public Task TransferInternalAsync(int fromAccountId, int toAccountId, decimal amount, string message)
        {
            var sender = _accounts.Accounts.First(a => a.Id == fromAccountId);
            var receiver = _accounts.Accounts.First(a => a.Id == toAccountId);
            sender.Balance -= amount;
            receiver.Balance += amount;

            Transactions.Add(new Transaction { FromAccountId = fromAccountId, ToAccountId = toAccountId, Amount = amount, Message = message, IsIncoming = false, TimeStamp = DateTime.Now, BalanceAtTransaction = sender.Balance });
            Transactions.Add(new Transaction { FromAccountId = fromAccountId, ToAccountId = toAccountId, Amount = amount, Message = message, IsIncoming = true, TimeStamp = DateTime.Now, BalanceAtTransaction = receiver.Balance });
            return Task.CompletedTask;
        }

        public Task TransferExternalAsync(int fromAccountId, string externalAccountNumber, decimal amount, string message)
        {
            var sender = _accounts.Accounts.First(a => a.Id == fromAccountId);
            sender.Balance -= amount;

            Transactions.Add(new Transaction { FromAccountId = fromAccountId, ExternalAccount = externalAccountNumber, Amount = amount, Message = message, IsIncoming = false, TimeStamp = DateTime.Now, BalanceAtTransaction = sender.Balance });
            return Task.CompletedTask;
        }

        public Task<IEnumerable<Transaction>> GetTransactionsByAccountIdAsync(int accountId)
            => Task.FromResult(Transactions.Where(t => (t.FromAccountId == accountId && !t.IsIncoming) || (t.ToAccountId == accountId && t.IsIncoming)));

        public IEnumerable<Transaction> GetAll() => Transactions;
        public Transaction? GetById(int id) => null;
        public string GetStringValue() => string.Empty;
        public decimal GetDecimalValue(int id) => 0m;
        public DateTime GetDateTimeValue() => DateTime.Now;
        public bool IsBoolTrue(bool boolValue) => boolValue;
    }

    private class InMemoryCardRepo : ICreditCardRepository
    {
        public List<CreditCard> Cards { get; } = new();

        public Task<IEnumerable<CreditCard>> GetCardsByUserIdAsync(int userId)
            => Task.FromResult(Cards.Where(c => c.UserId == userId));

        public Task<int> CreateCardAsync(CreditCard card)
        {
            card.Id = Cards.Count + 1;
            Cards.Add(card);
            return Task.FromResult(card.Id);
        }

        public Task<bool> DeleteCardAsync(int cardId, int userId)
        {
            var card = Cards.FirstOrDefault(c => c.Id == cardId && c.UserId == userId);
            if (card == null) return Task.FromResult(false);
            Cards.Remove(card);
            return Task.FromResult(true);
        }

        public IEnumerable<CreditCard> GetAll() => Cards;
        public CreditCard? GetById(int id) => Cards.FirstOrDefault(c => c.Id == id);
        public string GetStringValue() => string.Empty;
        public decimal GetDecimalValue(int id) => 0m;
        public DateTime GetDateTimeValue() => DateTime.Now;
        public bool IsBoolTrue(bool boolValue) => boolValue;
    }
}