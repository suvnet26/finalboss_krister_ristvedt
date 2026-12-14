namespace Internetbank.Core.Services;
using Entities;
using Interfaces;

public class RegUserService : IRegUserService
{
    public RegUserService()
    {
        
    }

    public Task<User> RegisterUserAsync(string ssn, string fName, string lName, string address, string email, string phone, string plainPassword)
    {
        throw new NotImplementedException();
    }
}

