namespace Internetbank.CustomerUI;

using Internetbank.Core.Entities;
using Internetbank.Core.Interfaces;
using Internetbank.Core.Services;
using Internetbank.Infrastructure;
using System;
using System.Globalization;

class Program
{
    public static async Task Main(string[] args)
    {
        string connectionString = File.ReadLines("../connectionString.txt").First();

        IUserRepository userRepo = new UserRepository(connectionString);
        IPasswordHash passwordHash = new PasswordHash();
        IRegUserService userService = new RegUserService(userRepo, passwordHash);
        IAuthService authService = new AuthService(userRepo);
        IBankAccountRepository accountRepo = new BankAccountRepository(connectionString);
        ITransactionRepository transactionRepo = new TransactionRepository(connectionString);
        ICreditCardRepository creditCardRepo = new CreditCardRepository(connectionString);
        IBankingService bankingService = new BankingService(accountRepo, transactionRepo, creditCardRepo);

        User? currentUser = null;

        // TEMPORARY: Generate hash for test database seeding
        //File.WriteAllText("../temp_hash.txt", passwordHash.PasswordHashForStorage("Password123!"));

        while (true)
        {
            Console.Clear();
            if (currentUser == null)
            {
                Console.WriteLine("=== INTERNETBANK CUSTOMER PORTAL ===");
                Console.WriteLine("1. Log in");
                Console.WriteLine("2. Register new account");
                Console.WriteLine("0. Exit");
                Console.Write("\nChoice: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        currentUser = await HandleLoginAsync(authService, userRepo);
                        //Not sure if Bcrypt issue, implementation issue or db issue, cant login. Check when done 
                        //implementing all features for the exercise! - FIXED
                        break;
                    case "2":
                        await HandleRegisterAsync(userService);
                        break;
                    case "0":
                        return;
                }
            }
            else
            {
                Console.WriteLine($"=== WELCOME, {currentUser.FName.ToUpper()} {currentUser.LName.ToUpper()} ===");
                Console.WriteLine("1. View my accounts & balances");
                Console.WriteLine("2. Transfer money");
                Console.WriteLine("3. View transaction history");
                Console.WriteLine("4. My credit cards");
                Console.WriteLine("0. Log out");
                Console.Write("\nChoice: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        await HandleAccountsMenuAsync(bankingService, accountRepo, currentUser.Id!.Value);
                        break;
                    case "2":
                        await HandleTransferAsync(bankingService, currentUser.Id!.Value);
                        break;
                    case "3":
                        await HandleTransactionHistoryAsync(bankingService, currentUser.Id!.Value);
                        break;
                    case "4":
                        await HandleCreditCardsAsync(bankingService, currentUser.Id!.Value);
                        break;
                    case "0":
                        currentUser = null;
                        break;
                }
            }
        }
    }

    static async Task HandleAccountsMenuAsync(IBankingService bankingService, IBankAccountRepository accountRepo, int userId)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- MY ACCOUNTS & BALANCES ---");
            var accounts = (await bankingService.GetUserAccountsAsync(userId)).ToList();

            if (!accounts.Any())
            {
                Console.WriteLine("No active accounts found.");
            }
            else
            {
                foreach (var acc in accounts)
                {
                    string typeName = acc.Id.HasValue ? accountRepo.GetAccountTypeByAccountId(acc.Id.Value) : "Standard";
                    Console.WriteLine($"[{acc.AccountNumber}] {acc.Name} ({typeName}) | Balance: {acc.Balance} SEK | Limit: {acc.TransactionLimit} SEK");
                }
            }

            Console.WriteLine("\n1. Open a new bank account");
            Console.WriteLine("0. Back to main menu");
            Console.Write("\nChoice: ");

            var choice = Console.ReadLine()?.Trim(); //I'm learning more about nullables than I want to at night
            if (choice == "0") return;

            if (choice == "1")
            {
                try
                {
                    var types = (await bankingService.GetAvailableAccountTypesAsync()).ToList();
                    Console.WriteLine("\nAvailable Account Types:");
                    foreach (var t in types)
                    {
                        Console.WriteLine($"{t.Id}. {t.Name} (Interest: {t.InterestRate}%, Limit: {t.TransactionLimit} SEK)");
                    }

                    if (!int.TryParse(Prompt("Select Account Type ID: "), out int typeId))
                    {
                        Pause("Invalid Account Type ID.");
                        continue;
                    }

                    string name = Prompt("Account Name (e.g., Savings, Personal etc): ");
                    var created = await bankingService.OpenNewAccountAsync(userId, name, typeId);
                    Pause($"Account '{created.Name}' created! Account Number: {created.AccountNumber}");
                }
                catch (Exception ex)
                {
                    Pause($"Could not create account: {ex.Message}");
                }
            }
        }
    }
    static async Task HandleTransferAsync(IBankingService bankingService, int userId)
    {
        Console.Clear();
        Console.WriteLine("--- TRANSFER MONEY ---");

        try
        {
            var accounts = (await bankingService.GetUserAccountsAsync(userId)).ToList();
            if (!accounts.Any())
            {
                Pause("You have no accounts to transfer from.");
                return;
            }

            Console.WriteLine("Your Accounts:");
            for (int i = 0; i < accounts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {accounts[i].Name} [{accounts[i].AccountNumber}] - Balance: {accounts[i].Balance} SEK");
            }

            if (!int.TryParse(Prompt("\nSelect source account (number): "), out int idx) || idx < 1 || idx > accounts.Count)
            {
                Pause("Invalid selection.");
                return;
            }

            var senderAccount = accounts[idx - 1];

            Console.WriteLine("\nTransfer Type:");
            Console.WriteLine("1. Internal transfer (to an account in this bank)");
            Console.WriteLine("2. External transfer (to an external bank/clearing number)");
            string typeChoice = Prompt("Choice: ");
            if (typeChoice != "1" && typeChoice != "2")
            {
                Pause("Invalid transfer type.");
                return;
            }

            bool isExternal = typeChoice == "2";
            string toAccountNumber = Prompt(isExternal ? "External Account Number: " : "Recipient Account Number: ");

            string amountInput = Prompt("Amount (SEK): ").Replace(',', '.');
            if (!decimal.TryParse(amountInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount) || amount <= 0)
            {
                Pause("Invalid amount.");
                return;
            }//If I died during this exercise, it was partially this ifs fault. And async stuff is fun, but you get too much of it in one day and you no longer want to do the awaiting. :3

            string message = Prompt("Message / Reference: ");

            await bankingService.TransferMoneyAsync(userId, senderAccount.AccountNumber, toAccountNumber, amount, message, isExternal);
            Pause($"Successfully transferred {amount} SEK to {toAccountNumber}!");
        }
        catch (Exception ex)
        {
            Pause($"Transfer failed: {ex.Message}");
        }
    }
    static async Task HandleTransactionHistoryAsync(IBankingService bankingService, int userId)
    {
        Console.Clear();
        Console.WriteLine("--- TRANSACTION HISTORY ---");

        try
        {
            var accounts = (await bankingService.GetUserAccountsAsync(userId)).ToList();
            if (!accounts.Any())
            {
                Pause("You have no accounts.");
                return;
            }

            for (int i = 0; i < accounts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {accounts[i].Name} [{accounts[i].AccountNumber}] (Balance: {accounts[i].Balance} SEK)");
            }

            if (!int.TryParse(Prompt("\nSelect account to view history: "), out int idx) || idx < 1 || idx > accounts.Count)
            {
                Pause("Invalid selection.");
                return;
            }

            var selected = accounts[idx - 1];
            var transactions = (await bankingService.GetAccountTransactionsAsync(userId, selected.Id!.Value)).ToList();

            Console.Clear();
            Console.WriteLine($"--- TRANSACTIONS FOR {selected.Name.ToUpper()} [{selected.AccountNumber}] ---");

            if (!transactions.Any())
            {
                Console.WriteLine("No transactions recorded for this account yet.");
            }
            else
            {
                foreach (var tx in transactions)
                {
                    string direction = tx.IsIncoming ? "+" : "-";
                    string counterparty = !string.IsNullOrWhiteSpace(tx.ExternalAccount)
                        ? $"External ({tx.ExternalAccount})"
                        : (tx.IsIncoming ? $"From Acc #{tx.FromAccountId}" : $"To Acc #{tx.ToAccountId}");

                    Console.WriteLine($"{tx.TimeStamp:yyyy-MM-dd HH:mm} | {direction}{tx.Amount} SEK | {counterparty} | \"{tx.Message}\" | Balance after: {tx.BalanceAtTransaction} SEK");
                } //This foreach made me cry ;(
            }

            Pause("");
        }
        catch (Exception ex)
        {
            Pause($"Could not load history: {ex.Message}");
        }
    }
    static async Task HandleCreditCardsAsync(IBankingService bankingService, int userId)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- MY CREDIT CARDS ---");
            var cards = (await bankingService.GetUserCreditCardsAsync(userId)).ToList();
            var accounts = (await bankingService.GetUserAccountsAsync(userId)).ToList();

            if (!cards.Any())
            {
                Console.WriteLine("You have no active credit cards.");
            }
            else
            {
                foreach (var card in cards)
                {
                    var linkedAcc = accounts.FirstOrDefault(a => a.Id == card.AccountId);
                    string accLabel = linkedAcc != null ? $"{linkedAcc.Name} [{linkedAcc.AccountNumber}]" : $"Account ID {card.AccountId}";
                    Console.WriteLine($"ID: {card.Id} | Card: {card.CardNumber} | Expires: {card.ExpiresAt:MM/yy} | Linked to: {accLabel}");
                }
            }

            Console.WriteLine("\n1. Order a new credit card");
            Console.WriteLine("2. Cancel / block a credit card");
            Console.WriteLine("0. Back to main menu");
            Console.Write("\nChoice: ");

            var choice = Console.ReadLine()?.Trim();
            if (choice == "0") return;

            try
            {
                if (choice == "1")
                {
                    if (!accounts.Any())
                    {
                        Pause("You need at least one bank account to link a credit card.");
                        continue;
                    }

                    Console.WriteLine("\nSelect account to link the card to:");
                    for (int i = 0; i < accounts.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {accounts[i].Name} [{accounts[i].AccountNumber}]");
                    }

                    if (!int.TryParse(Prompt("Choice: "), out int accIdx) || accIdx < 1 || accIdx > accounts.Count)
                    {
                        Pause("Invalid selection.");
                        continue;
                    }

                    var newCard = await bankingService.IssueCreditCardAsync(userId, accounts[accIdx - 1].Id!.Value);
                    Pause($"New card issued! Card Number: {newCard.CardNumber}, Expires: {newCard.ExpiresAt:MM/yy}");
                }
                else if (choice == "2")
                {
                    if (!int.TryParse(Prompt("Enter Card ID to cancel: "), out int cardId))
                    {
                        Pause("Invalid Card ID.");
                        continue;
                    }

                    await bankingService.CancelCreditCardAsync(userId, cardId);
                    Pause("Credit card cancelled.");
                }
            }
            catch (Exception ex)
            {
                Pause($"Card operation failed: {ex.Message}");
            }
        }
    }
    static async Task<User?> HandleLoginAsync(IAuthService authService, IUserRepository userRepository)
    {
        Console.Clear();
        Console.WriteLine("--- LOG IN ---");
        string ssn = Prompt("SSN: ");
        string password = Prompt("Password: ");

        try
        {
            var validLogin = await authService.AuthAsync(password, ssn);
            if (!validLogin)
            {
                Pause("Invalid credentials or inactive account.");
                return null;
            }
            else
            {
                return await userRepository.GetUserBySSNAsync(ssn);
            }

        }
        catch (Exception ex)
        {
            Pause($"Login failed: {ex.Message}");
            return null;
        }
    }

    static async Task HandleRegisterAsync(IRegUserService userService)
    {
        Console.Clear();
        Console.WriteLine("--- REGISTER NEW CUSTOMER ---");
        try
        {
            var user = await userService.RegisterUserAsync(
                ssn: Prompt("SSN: "),
                fName: Prompt("First name: "),
                lName: Prompt("Last name: "),
                address: Prompt("Address: "),
                email: Prompt("Email: "),
                phone: Prompt("Phone number: "),
                plainPassword: Prompt("Password: ")
            );

            Pause($"Account created for {user.FName} {user.LName}! A default bank account has been opened. You can now log in.");
        }
        catch (Exception ex)
        {
            Pause($"Registration failed: {ex.Message}");
        }
    }

    static string Prompt(string label)
    {
        Console.Write(label);
        return Console.ReadLine() ?? string.Empty;
    }

    static void Pause(string message)
    {
        Console.WriteLine($"\n{message}");
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }
}
