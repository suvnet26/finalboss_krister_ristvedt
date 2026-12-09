namespace Internetbank.Core.Interfaces;

public interface IRepository<T> where T : class
{
    string GetStringValue(); //Unusable?
    int GetIntValue(int intValue);
    decimal GetDecimalValue(int id);
    DateTime GetDateTimeValue(); //Unusable?
    T? GetById(int id); //Glöm inte business logic som hindrar att man kan komma åt saker man inte bör, så som lösenord
    IEnumerable<T> GetAll(); //För att enkelt få listor, dicts etc., alltså allt som kan 'loopas igenom'
    bool IsBoolTrue(bool boolValue); // För att enkelt kolla bool-värde, och/eller använda dom för test(e.g Assert.True/False)

}