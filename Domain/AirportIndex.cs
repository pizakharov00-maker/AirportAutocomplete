using AirportAutocomplete.Domain.Comparer;
using AirportAutocomplete.Utils;

namespace AirportAutocomplete.Domain;

/// <summary>
/// Индекс для быстрого поиска по CSV колонке.
/// Хранит ключи и смещения строк.
/// </summary>
public class AirportIndex
{
    private readonly List<AirportIndexEntry> _entries = new();
    private readonly FileLineReader _reader;
    private readonly CsvParser _parser;
    private readonly IKeyComparer _comparer;
    private readonly int _columnIndex;

    public AirportIndex(FileLineReader reader, CsvParser parser, int columnIndex, IKeyComparer comparer)
    {
        _reader = reader;
        _parser = parser;
        _columnIndex = columnIndex;
        _comparer = comparer;
        BuildIndex();
    }

    /// <summary>
    /// Построение индекса: для каждой строки сохраняется ключ и смещение в файле.
    /// </summary>
    private void BuildIndex()
    {
        long offset = 0;
        foreach (var line in _reader.ReadLinesWithOffset())
        {
            var columns = _parser.ParseLine(line);
            if (_columnIndex >= columns.Length) continue;

            string key = columns[_columnIndex];
            _entries.Add(new AirportIndexEntry { Key = key, Offset = offset });

            // смещение увеличивается на длину строки + символ конца строки
            offset += line.Length + Environment.NewLine.Length;
        }

        // Сортировка индекса для быстрого бинарного поиска
        _entries.Sort((a, b) => _comparer.Compare(a.Key, b.Key));
    }

    /// <summary>
    /// Поиск всех строк, где колонка начинается с указанного префикса.
    /// Используется бинарный поиск для оптимальной скорости.
    /// </summary>
    public List<string> Search(string prefix)
    {
        var result = new List<string>();
        int left = 0, right = _entries.Count - 1;

        // Бинарный поиск начала диапазона совпадений
        while (left <= right)
        {
            int mid = (left + right) / 2;
            int cmp = _comparer.ComparePrefix(_entries[mid].Key, prefix);
            if (cmp < 0) left = mid + 1;
            else right = mid - 1;
        }

        // Сбор всех строк с совпадающим префиксом
        for (int i = left; i < _entries.Count; i++)
        {
            if (!_entries[i].Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) break;
            string line = _reader.ReadLineAtOffset(_entries[i].Offset);
            result.Add($"{_entries[i].Key}[{line}]");
        }

        return result;
    }
}