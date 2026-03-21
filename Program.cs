using AirportAutocomplete.Service;

namespace AirportAutocomplete;

/// <summary>
/// Главный класс программы. Запускает консольный поиск.
/// </summary>
internal class Program
{
    static void Main(string[] args)
    {
        // Проверяем количество аргументов
        if (args.Length != 3)
        {
            Console.WriteLine("Использование: <путь_к_файлу> <номер_колонки> <тип_колонки: string|numeric>");
            return;
        }

        string filePath = args[0];

        // Проверка корректности номера колонки
        if (!int.TryParse(args[1], out int columnNumber) || columnNumber < 1)
        {
            Console.WriteLine("Ошибка: номер колонки должен быть положительным числом.");
            return;
        }

        // Проверка корректности типа колонки
        string columnType = args[2].ToLower();
        if (columnType != "string" && columnType != "numeric")
        {
            Console.WriteLine("Ошибка: тип колонки должен быть 'string' или 'numeric'.");
            return;
        }

        try
        {
            // Создаем сервис поиска, передаем индекс колонки (1-based), так как пользователь вводит 1-based
            var searchService = new SearchService(filePath, columnNumber, columnType);

            Console.WriteLine("Программа запущена. Для выхода введите '!quit'.");

            // Основной интерактивный цикл
            while (true)
            {
                Console.Write("Введите текст для поиска: ");
                string? input = Console.ReadLine();

                if (input == "!quit") 
                {
                    break; // Завершение программы
                }

                if (input == null)
                {
                    continue;
                }

                // Выполняем поиск и измеряем время
                var results = searchService.Search(input, out long elapsedMs);

                // Выводим найденные строки
                foreach (var line in results)
                    Console.WriteLine(line);

                Console.WriteLine($"Найдено строк: {results.Count}, время поиска: {elapsedMs} мс\n");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла ошибка: {ex.Message}");
        }
    }
}