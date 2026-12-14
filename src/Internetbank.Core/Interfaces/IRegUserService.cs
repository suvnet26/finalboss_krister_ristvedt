namespace Internetbank.Core.Interfaces;
using Entities;

public interface IRegUserService
{
        Task<User> RegisterUserAsync(
        string ssn, string fName, string lName, 
        string address, string email, string phone, string plainPassword);
}