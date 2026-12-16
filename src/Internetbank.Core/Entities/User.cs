namespace Internetbank.Core.Entities;

public class User
{
    public int? Id { get; set; }
    public string SSN { get; set; } = string.Empty;
    public string FName { get; set; } = string.Empty;
    public string LName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    //string Password{get;set;}
    //USe in admin program only?
}