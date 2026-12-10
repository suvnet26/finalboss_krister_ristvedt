namespace Internetbank.Core.Entities;

public class User
{
    int? Id{get;set;}
    string SSN{get;set;} = string.Empty;
    string FName{get;set;} = string.Empty;
    string LName{get;set;} = string.Empty;
    string Address{get;set;} = string.Empty;
    string Email{get;set;} = string.Empty;
    string PhoneNumber{get;set;} = string.Empty;
    string Password{get;set;} = string.Empty;
    bool IsActive{get;set;}

    //string Password{get;set;}
    //USe in admin program only?
}