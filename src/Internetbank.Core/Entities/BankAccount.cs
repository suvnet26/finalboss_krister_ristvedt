namespace Internetbank.Core.Entities;

public class BankAccount
{
    public int? Id { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int AccountTypeId { get; set; }
    public decimal Balance { get; set; }
    public int TransactionLimit { get; set; }
    public bool IsActive { get; set; }
}
