namespace Internetbank.Core.Interfaces;

public interface IRepository<T> where T : class
{
    void ShowStringValue(string textContent); //Unusable?
    string GetStringValue(string textContent); //Unusable?
    void ShowIntValue(int intValue); //Unusable?
    int GetIntValue(int intValue);
    void ShowDecimalValue(decimal decimalValue); //Unusable?
    decimal GetDecimalValue(int id);
    void ShowDateTimeValue(DateTime dateTimeValue); //Unusable?
    DateTime GetDateTimeValue(DateTime dateTimeValue); //Unusable?
    T? GetById(int id); //Glöm inte business logic som hindrar att man kan komma åt saker man inte bör, så som lösenord
    IEnumerable<T> GetAll(); //För att enkelt få listor, dicts etc., alltså allt som kan 'loopas igenom'
    bool IsBoolTrue(bool boolValue); // För att enkelt kolla bool-värde, och/eller använda dom för test(e.g Assert.True/False)

}