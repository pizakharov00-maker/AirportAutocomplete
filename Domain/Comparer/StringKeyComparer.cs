namespace AirportAutocomplete.Domain.Comparer;

/// <summary>
/// Сравнение строковых ключей.
/// Используется для лексикографической сортировки.
/// </summary>
public class StringKeyComparer : IKeyComparer
{
    public int Compare(string a, string b)
    {
        return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Сравнивает строку с префиксом (для бинарного поиска в отсортированном массиве).
    /// Возвращает -1 если строка < префикса, 0 если совпадает, 1 если строка > префикса.
    /// </summary>
    public int ComparePrefix(string a, string prefix)
    {
        // Сравниваем первые min(a.Length, prefix.Length) символов
        int cmp = string.Compare(a, 0, prefix, 0, prefix.Length, StringComparison.OrdinalIgnoreCase);
        if (cmp != 0) return cmp;

        // Если префикс совпадает, проверяем длину
        // Если a длиннее - это потенциальное совпадение, возвращаем 0
        if (a.Length >= prefix.Length) return 0;
        
        // Если a короче префикса - это не совпадение
        return -1;
    }
}