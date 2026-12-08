namespace Internetbank.Core.Entities;

public class BankAccount
{
    int? Id{get;set;}
    string AccountNumber{get;set;}
    int PrimaryUserID{get;set;}
    string Name{get;set;}
    int AccountTypeId{get;set;}
    decimal Balance{get;set;}
    int TransactionLimit{get; set;}
    bool IsActive{get;set;}
}
