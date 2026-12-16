namespace Internetbank.Core.Entities;

public class Transaction
{
    public int? Id { get; set; }
    public int? ToAccountId { get; set; }
    public int? FromAccountId { get; set; }
    public string? ExternalAccount { get; set; }
    public decimal Amount { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime TimeStamp { get; set; }
    public bool IsIncoming { get; set; }
    public decimal BalanceAtTransaction { get; set; }
}