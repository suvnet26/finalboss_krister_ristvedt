namespace Internetbank.Core.Interfaces;
using Entities;

public interface IRepository<T> where T : class
{
    void ShowStringValue(string textContent);
    string GetStringValue(string textContent);
    void ShowIntValue(int intValue);
    int GetIntValue(int intValue);
    void ShowDecimalValue(decimal decimalValue);
    decimal GetDecimalValue(decimal decimalValue);
    void ShowDateTimeValue(DateTime dateTimeValue);
    DateTime GetDateTimeValue(DateTime dateTimeValue);
    T? GetById(int id); //Glöm inte business logic som hindrar att man kan komma åt saker man inte bör, så som lösenord
    IEnumerable<T> GetAll(); //För att enkelt få listor, dicts etc., alltså allt som kan 'loopas igenom'
    bool IsBoolTrue(bool boolValue); // För att enkelt kolla bool-värde, och/eller använda dom för test(e.g Assert.True/False)

}