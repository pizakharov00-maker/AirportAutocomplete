using System.Text;

namespace AirportAutocomplete.Utils;

/// <summary>
/// Собственный CSV-парсер без сторонних библиотек.
/// Обрабатывает кавычки и экранирование.
/// </summary>
public class CsvParser
{
    public string[] ParseLine(string line)
    {
        var result = new List<string>();
        bool inQuotes = false;
        var sb = new StringBuilder();

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    // "" внутри кавычек = один символ "
                    sb.Append('"');
                    i++;
                }
                else
                {
                    // Переключение режима кавычек
                    inQuotes = !inQuotes;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                // Конец поля
                result.Add(sb.ToString());
                sb.Clear();
            }
            else
            {
                sb.Append(c);
            }
        }

        // Добавляется последнее поле
        result.Add(sb.ToString());
        return result.ToArray();
    }

    /// <summary>
    /// Удаляет кавычки из значения CSV (если они окружают значение).
    /// </summary>
    public static string UnquoteIfNeeded(string value)
    {
        if (value.Length >= 2 && value[0] == '"' && value[value.Length - 1] == '"')
        {
            return value.Substring(1, value.Length - 2).Replace("\"\"", "\"");
        }
        return value;
    }
}