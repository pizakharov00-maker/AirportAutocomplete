namespace AirportAutocomplete.Domain.Comparer;

/// <summary>
/// Сравнение строковых ключей.
/// </summary>
public class StringKeyComparer : IKeyComparer
{
    public int Compare(string a, string b) => string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
    public int ComparePrefix(string a, string prefix) => string.Compare(a, prefix, StringComparison.OrdinalIgnoreCase);
}