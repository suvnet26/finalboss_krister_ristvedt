namespace Internetbank.Core.Entities;

public class AccountType
{
    int? Id{get;set;}
    string Name{get;set;}
    int TransactionLimit{get;set;}
    decimal InterestRate{get;set;}
}