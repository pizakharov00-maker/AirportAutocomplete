using AirportAutocomplete.Domain.Comparer;
using AirportAutocomplete.Utils;

namespace AirportAutocomplete.Domain;

/// <summary>
/// Индекс для очень быстрого поиска по CSV колонке.
/// Использует Trie-дерево для O(k) поиска префикса, где k - длина префикса.
/// Минимизирует использование памяти, не сохраняя сами данные.
/// </summary>
public class AirportIndex
{
    private readonly TrieNode _root = new();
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
    /// Построение Trie-индекса: для каждой строки ключ вставляется в дерево с сохранением смещения.
    /// </summary>
    private void BuildIndex()
    {
        foreach (var (line, byteOffset) in _reader.ReadLinesWithByteOffset())
        {
            var columns = _parser.ParseLine(line);
            if (_columnIndex >= columns.Length) continue;

            string key = columns[_columnIndex];
            if (string.IsNullOrEmpty(key)) continue;

            // Вставляем ключ в Trie
            InsertKeyIntoTrie(key, byteOffset);
        }
    }

    /// <summary>
    /// Вставляет ключ в Trie-дерево с сохранением смещения строки.
    /// </summary>
    private void InsertKeyIntoTrie(string key, long byteOffset)
    {
        var node = _root;
        string lowerKey = key.ToLower();

        // Идём по символам ключа, создавая узлы при необходимости
        foreach (char c in lowerKey)
        {
            if (!node.Children.ContainsKey(c))
            {
                node.Children[c] = new TrieNode();
            }
            node = node.Children[c];
        }

        // Отмечаем конец ключа и сохраняем смещение
        node.IsEndOfKey = true;
        node.Entries.Add((key, byteOffset));
    }

    /// <summary>
    /// Поиск всех строк, где колонка начинается с указанного префикса.
    /// Использует Trie для O(k) навигации, затем сортирует результаты.
    /// </summary>
    public List<string> Search(string prefix)
    {
        var results = new List<(string Key, long Offset, string FullLine)>();

        if (string.IsNullOrEmpty(prefix))
            return new List<string>();

        // Идём по Trie до конца префикса
        var node = FindTrieNodeByPrefix(prefix);
        if (node == null)
            return new List<string>();

        // Собираем все записи, начинающиеся с этого префикса (рекурсивно)
        CollectEntriesFromNode(node, prefix, results);

        // Сортируем результаты по ключу используя компаратор
        results.Sort((a, b) => _comparer.Compare(a.Key, b.Key));

        // Форматируем вывод
        return results.Select(r => $"{r.Key}[{r.FullLine}]").ToList();
    }

    /// <summary>
    /// Находит узел Trie, соответствующий префиксу.
    /// Возвращает null если префикс не найден.
    /// </summary>
    private TrieNode? FindTrieNodeByPrefix(string prefix)
    {
        var node = _root;
        string lowerPrefix = prefix.ToLower();

        foreach (char c in lowerPrefix)
        {
            if (!node.Children.ContainsKey(c))
                return null;

            node = node.Children[c];
        }

        return node;
    }

    /// <summary>
    /// Рекурсивно собирает все записи в поддереве, начинающихся с данного префикса.
    /// </summary>
    private void CollectEntriesFromNode(TrieNode node, string prefix, List<(string, long, string)> results)
    {
        // Если это конец ключа, добавляем все записи из листа
        if (node.IsEndOfKey)
        {
            foreach (var (key, offset) in node.Entries)
            {
                // Проверяем, что начинается с исходного префикса (регистронезависимо)
                if (key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    string fullLine = _reader.ReadLineAtByteOffset(offset);
                    if (!string.IsNullOrEmpty(fullLine))
                    {
                        results.Add((key, offset, fullLine));
                    }
                }
            }
        }

        // Рекурсивно обходим всех потомков
        foreach (var child in node.Children.Values)
        {
            CollectEntriesFromNode(child, prefix, results);
        }
    }
}