namespace AirportAutocomplete.Domain.Comparer;

/// <summary>
/// Сравнение числовых ключей.
/// </summary>
public class NumericKeyComparer : IKeyComparer
{
    public int Compare(string a, string b)
    {
        if (!double.TryParse(a, out double da)) da = double.MinValue;
        if (!double.TryParse(b, out double db)) db = double.MinValue;
        return da.CompareTo(db);
    }

    public int ComparePrefix(string a, string prefix)
    {
        if (!double.TryParse(a, out double da)) return -1;
        if (!double.TryParse(prefix, out double dp)) return da < dp ? -1 : (da > dp ? 1 : 0);
        return da.CompareTo(dp);
    }
}