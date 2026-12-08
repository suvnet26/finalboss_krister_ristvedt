namespace Internetbank.Core.Entities;

public class User
{
    int? Id{get;set;}
    string SSN{get;set;}
    string FName{get;set;}
    string LName{get;set;}
    string Address{get;set;}
    string Email{get;set;}
    string PhoneNumber{get;set;}
    string Password{get;set;}

    //string Password{get;set;}
    //USe in admin program only?
}