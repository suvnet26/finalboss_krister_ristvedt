namespace Internetbank.Core.Entities;

public class AccountOwnership
{
    public int UserId { get; set; }
    public int AccountId { get; set; }
    public int OwnerSlot { get; set; }
}