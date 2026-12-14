namespace Internetbank.Core.Entities;

public class AccountOwnership
{
    int UserId{get;set;}
    int BankAccountId{get;set;}
    public int OwnerSlot{get;set;}
}