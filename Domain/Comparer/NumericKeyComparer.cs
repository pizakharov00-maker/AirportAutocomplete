namespace AirportAutocomplete.Domain.Comparer;

/// <summary>
/// Сравнение числовых ключей.
/// </summary>
public class NumericKeyComparer : IKeyComparer
{
    public int Compare(string a, string b)
    {
        // Пытаемся спарсить оба значения как double
        if (!double.TryParse(a, out double da)) da = double.MinValue;
        if (!double.TryParse(b, out double db)) db = double.MinValue;
        return da.CompareTo(db);
    }

    /// <summary>
    /// Сравнивает строку с числовым префиксом.
    /// Это работает для начальных цифр числа.
    /// </summary>
    public int ComparePrefix(string a, string prefix)
    {
        // Пытаемся спарсить префикс как число
        if (!double.TryParse(prefix, out double prefixNum))
        {
            // Если префикс - не валидное число, то это фильтр на цифры
            // Проверяем, начинается ли строка с префикса
            return a.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? 0 : 
                   string.Compare(a, prefix, StringComparison.OrdinalIgnoreCase);
        }

        // Если префикс - валидное число, сравниваем как числа
        if (!double.TryParse(a, out double aNum)) aNum = double.MinValue;
        
        // Для чисел: если a == prefix, это совпадение
        if (aNum == prefixNum) return 0;
        return aNum.CompareTo(prefixNum);
    }
}