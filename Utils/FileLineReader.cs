using System.Text;

namespace AirportAutocomplete.Utils;

/// <summary>
/// Читает файл построчно с правильным статэрезом UTF-8 смещений.
/// Возвращает строки с их байтовыми позициями в файле.
/// </summary>
public class FileLineReader
{
    private readonly string _filePath;
    private readonly Encoding _encoding = Encoding.UTF8;

    public FileLineReader(string filePath)
    {
        _filePath = filePath;
    }

    /// <summary>
    /// Читает файл построчно, вознвращает кортежи (строка, байтовое смещение начала строки).
    /// </summary>
    public IEnumerable<(string Line, long ByteOffset)> ReadLinesWithByteOffset()
    {
        using var fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var sr = new StreamReader(fs, _encoding, detectEncodingFromByteOrderMarks: true);

        long byteOffset = 0;
        string? line;

        while ((line = sr.ReadLine()) != null)
        {
            yield return (line, byteOffset);

            // Вычис действительное смещение в байтах:
            // Кодируем строку в UTF-8 и добавляем длину разделителя строк
            byte[] lineBytes = _encoding.GetBytes(line);
            byte[] newlineBytes = _encoding.GetBytes(Environment.NewLine);
            byteOffset += lineBytes.Length + newlineBytes.Length;
        }
    }

    /// <summary>
    /// Читает одну строку по байтовому смещению.
    /// </summary>
    public string ReadLineAtByteOffset(long byteOffset)
    {
        using var fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        fs.Seek(byteOffset, SeekOrigin.Begin);
        using var sr = new StreamReader(fs, _encoding);
        return sr.ReadLine() ?? string.Empty;
    }
}