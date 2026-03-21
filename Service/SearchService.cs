using AirportAutocomplete.Domain;
using AirportAutocomplete.Domain.Comparer;
using AirportAutocomplete.Utils;

namespace AirportAutocomplete.Service;

/// <summary>
/// Сервис поиска. 
/// Строит индекс и выполняет поиск по префиксу.
/// </summary>
public class SearchService
{
    private readonly AirportIndex _index;
    
    public SearchService(string filePath, int columnIndex, string columnType)
    {
        // Валидация параметров
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Путь файла не может быть пустым", nameof(filePath));
        
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл не найден: {filePath}");
        
        if (columnIndex < 1)
            throw new ArgumentException("Индекс колонки должен быть >= 1", nameof(columnIndex));
        
        if (string.IsNullOrWhiteSpace(columnType))
            throw new ArgumentException("Тип колонки не может быть пустым", nameof(columnType));

        var reader = new FileLineReader(filePath);
        var parser = new CsvParser();

        // Выбор сравнивателя по типу колонки
        IKeyComparer comparer = columnType == "numeric" ? new NumericKeyComparer() : new StringKeyComparer();

        // Создание индекса для поиска (передаём 0-based индекс)
        _index = new AirportIndex(reader, parser, columnIndex - 1, comparer);
    }

    /// <summary>
    /// Выполняет поиск по префиксу в указанной колонке.
    /// </summary>
    /// <param name="prefix">Префикс для поиска</param>
    /// <param name="elapsedMs">Возвращает время поиска в миллисекундах</param>
    /// <returns>Список найденных строк</returns>
    public List<string> Search(string? prefix, out long elapsedMs)
    {
        if (string.IsNullOrEmpty(prefix))
        {
            elapsedMs = 0;
            return new List<string>();
        }

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var results = _index.Search(prefix);
        stopwatch.Stop();
        elapsedMs = stopwatch.ElapsedMilliseconds;
        return results;
    }
}