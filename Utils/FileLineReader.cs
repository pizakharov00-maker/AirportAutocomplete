namespace AirportAutocomplete.Utils;

/// <summary>
/// Читает файл построчно, возвращает строки и их смещения.
/// </summary>
public class FileLineReader
{
    private readonly string _filePath;

    public FileLineReader(string filePath)
    {
        _filePath = filePath;
    }

    public IEnumerable<string> ReadLinesWithOffset()
    {
        using var sr = new StreamReader(_filePath);
        string line;
        while ((line = sr.ReadLine()) != null)
            yield return line;
    }

    public string ReadLineAtOffset(long offset)
    {
        using var fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        fs.Seek(offset, SeekOrigin.Begin);
        using var sr = new StreamReader(fs);
        return sr.ReadLine() ?? "";
    }
}