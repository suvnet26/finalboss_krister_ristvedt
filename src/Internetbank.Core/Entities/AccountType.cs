namespace Internetbank.Core.Entities;

public class AccountType
{
    public int? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TransactionLimit { get; set; }
    public decimal InterestRate { get; set; }
}