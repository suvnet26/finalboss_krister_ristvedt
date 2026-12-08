namespace Internetbank.Core.Entities;

public class Transaction
{
    int? Id{get;set;}
    int? ToAccountId{get;set;}
    int? FromAccountId{get;set;}
    int? ExternalAccount{get;set;}
    decimal Amount{get;set;}
    string Message{get;set;}
    DateTime TimeStamp{get;set;}
    bool IsIncoming{get;set;}
    decimal BalanceAtTransaction{get;set;}
}