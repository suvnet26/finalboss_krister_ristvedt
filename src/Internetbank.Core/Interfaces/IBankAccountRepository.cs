namespace Internetbank.Core.Interfaces;
using Entities;

public interface IBankAccountRepository : IRepository<BankAccount>
{
    BankAccount GetAccountByAccountNumber(string accountNumber);
    decimal GetBalanceForAccount(string accountNumber);
    string GetAccountTypeByAccountId(int id);
    string GetAccountTypeByAccountNumber(string accountNumber);
    int GetTransactionLimitByAccountNumber(string accountNumber);
    //string GetByName();
}