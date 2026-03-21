namespace AirportAutocomplete.Domain;

/// <summary>
/// Узел префиксного дерева (Trie).
/// Хранит дочерние узлы и информацию о строках, заканчивающихся в этом узле.
/// </summary>
public class TrieNode
{
    /// <summary>
    /// Словарь дочерних узлов, ключ - символ (регистронезависимый).
    /// </summary>
    public Dictionary<char, TrieNode> Children { get; } = new();

    /// <summary>
    /// Список (ключ, смещение) для всех строк, чей ключ заканчивается в этом узле.
    /// </summary>
    public List<(string Key, long Offset)> Entries { get; } = new();

    /// <summary>
    /// Флаг: является ли этот узел концом ключа.
    /// </summary>
    public bool IsEndOfKey { get; set; }
}
