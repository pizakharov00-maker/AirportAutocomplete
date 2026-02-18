namespace AirportAutocomplete.Domain.Comparer;

/// <summary>
/// Интерфейс для сравнения ключей (строк или чисел) при сортировке и поиске.
/// </summary>
public interface IKeyComparer
{
    int Compare(string a, string b);
    int ComparePrefix(string a, string prefix);
}