namespace Internetbank.CustomerUI;

using Internetbank.Core.Entities;
using Internetbank.Core.Interfaces;
using Internetbank.Core.Services;
using Internetbank.Infrastructure;
using System;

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
                Console.WriteLine("1. View my accounts & balances (Coming soon)");
                Console.WriteLine("2. Transfer money (Coming soon)");
                Console.WriteLine("3. View transaction history (Coming soon)");
                Console.WriteLine("4. My credit cards (Coming soon)");
                Console.WriteLine("0. Log out");
                Console.Write("\nChoice: ");

                switch (Console.ReadLine())
                {
                    case "1":
                    case "2":
                    case "3":
                    case "4":
                        Pause("One day when I am a big developer, there will be content here. :)");
                        break;
                    case "0":
                        currentUser = null;
                        break;
                }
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
