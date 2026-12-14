namespace Internetbank.Core.Entities;

public class AccountOwnership
{
    public int UserId{get;set;}
    public int BankAccountId{get;set;}
    public int OwnerSlot{get;set;}
}