namespace Internetbank.Core.Interfaces;

using Entities;

public interface IAccountOwnership : IRepository<AccountOwnership>
{
    //List<Tuple<string, string, int>> ListAllOwners();
    List<(string, string, int)> ListAllOwners();
}