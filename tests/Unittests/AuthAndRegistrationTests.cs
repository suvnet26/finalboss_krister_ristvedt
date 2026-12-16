namespace Unittests;

using Internetbank.Core.Entities;
using Internetbank.Core.Interfaces;
using Internetbank.Core.Services;

public class AuthAndRegistrationTests
{
    [Fact]
    public void PasswordHash_ValidPassword_GeneratesVerifiableEnhancedHash()
    {
        // Arrange
        var hasher = new PasswordHash();
        string plainPassword = "Password123!";

        // Act
        string hash = hasher.PasswordHashForStorage(plainPassword);

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(hash));
        Assert.NotEqual(plainPassword, hash);
        Assert.True(BCrypt.Net.BCrypt.EnhancedVerify(plainPassword, hash));
    }

    [Fact]
    public async Task AuthService_ValidActiveUser_ReturnsTrue()
    {
        // Arrange
        var hasher = new PasswordHash();
        var repo = new InMemoryUserRepository();
        repo.Users.Add(new User
        {
            Id = 1,
            SSN = "199001011234",
            Password = hasher.PasswordHashForStorage("Secret123!"),
            IsActive = true
        });
        var authService = new AuthService(repo);

        // Act
        bool result = await authService.AuthAsync("Secret123!", "199001011234");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task AuthService_WrongPasswordOrInactiveUser_ReturnsFalse()
    {
        // Arrange
        var hasher = new PasswordHash();
        var repo = new InMemoryUserRepository();
        repo.Users.Add(new User
        {
            Id = 1,
            SSN = "199001011234",
            Password = hasher.PasswordHashForStorage("Secret123!"),
            IsActive = true
        });
        repo.Users.Add(new User
        {
            Id = 2,
            SSN = "199505051234",
            Password = hasher.PasswordHashForStorage("Secret123!"),
            IsActive = false
        });
        var authService = new AuthService(repo);

        // Act
        bool wrongPasswordResult = await authService.AuthAsync("WrongPass!", "199001011234");
        bool inactiveUserResult = await authService.AuthAsync("Secret123!", "199505051234");
        bool unknownUserResult = await authService.AuthAsync("Secret123!", "000000000000");

        // Assert
        Assert.False(wrongPasswordResult);
        Assert.False(inactiveUserResult);
        Assert.False(unknownUserResult);
    }

    [Fact]
    public async Task RegUserService_NewUser_CreatesActiveUserAndDefaultAccount()
    {
        // Arrange
        var repo = new InMemoryUserRepository();
        var hasher = new PasswordHash();
        var regService = new RegUserService(repo, hasher);

        // Act
        var user = await regService.RegisterUserAsync(
            " 199202021234 ", "Anna", "Svensson", "Storgatan 1", "anna@test.se", "0701234567", "MyPass123!");

        // Assert
        Assert.Equal("199202021234", user.SSN);
        Assert.True(user.IsActive);
        Assert.NotNull(repo.LastCreatedAccount);
        Assert.Equal(10, repo.LastCreatedAccount!.AccountNumber.Length);
        Assert.Equal(0.00m, repo.LastCreatedAccount.Balance);
        Assert.Equal(25000, repo.LastCreatedAccount.TransactionLimit);
    }

    [Fact]
    public async Task RegUserService_DuplicateSSN_ThrowsInvalidOperationException()
    {
        // Arrange
        var repo = new InMemoryUserRepository();
        var hasher = new PasswordHash();
        var regService = new RegUserService(repo, hasher);
        await regService.RegisterUserAsync("199202021234", "Anna", "Svensson", "Addr", "a@b.se", "070111", "Pass1!");

        // Act
        Func<Task> act = () => regService.RegisterUserAsync(
            "199202021234", "Anna", "Svensson", "Addr", "a@b.se", "070111", "Pass1!");

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(act);
    }

    private class InMemoryUserRepository : IUserRepository
    {
        public List<User> Users { get; } = new();
        public BankAccount? LastCreatedAccount { get; private set; }

        public Task<User?> GetUserBySSNAsync(string ssn)
            => Task.FromResult(Users.FirstOrDefault(u => u.SSN == ssn));

        public Task<int> CreateUserAsync(User user)
        {
            user.Id = Users.Count + 1;
            Users.Add(user);
            return Task.FromResult(user.Id.Value);
        }

        public Task<int> CreateUserWithStandardAccountAsync(User user, BankAccount defaultAccount, AccountOwnership ownership)
        {
            user.Id = Users.Count + 1;
            Users.Add(user);
            defaultAccount.Id = 1;
            LastCreatedAccount = defaultAccount;
            return Task.FromResult(user.Id.Value);
        }

        public Task UpdatePasswordHashAsync(int userId, string newHash) => Task.CompletedTask;
        public IEnumerable<User> GetAll() => Users;
        public User? GetById(int id) => Users.FirstOrDefault(u => u.Id == id);
        public string GetStringValue() => string.Empty;
        public decimal GetDecimalValue(int id) => 0m;
        public DateTime GetDateTimeValue() => DateTime.Now;
        public bool IsBoolTrue(bool boolValue) => boolValue;
    }
}