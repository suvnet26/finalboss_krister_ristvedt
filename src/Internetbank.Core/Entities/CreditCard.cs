namespace Internetbank.Core.Entities;

public class CreditCard
{
    int Id{get;set;}
    int AccountId{get; set;}
    int UserId{get;set;}
    string CardNumber{get;set;}
    DateOnly ExpiresAt{get;set;}
}