namespace Internetbank.Core.Entities;

public class AccountType
{
    public int? Id{get;set;}
    public string Name{get;set;}
    public int TransactionLimit{get;set;}
    public decimal InterestRate{get;set;}
}