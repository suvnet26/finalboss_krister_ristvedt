namespace Internetbank.Core.Entities;

public class CreditCard
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public int UserId { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }

}