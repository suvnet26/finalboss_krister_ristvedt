namespace Internetbank.Core.Entities;

public class BankAccount
{
    public int? Id{get;set;}
    public string AccountNumber{get;set;}
    public string Name{get;set;}
    public int AccountTypeId{get;set;}
    public decimal Balance{get;set;}
    public int TransactionLimit{get; set;}
    public bool IsActive{get;set;}
}
