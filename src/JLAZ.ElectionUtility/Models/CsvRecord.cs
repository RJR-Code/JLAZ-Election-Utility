namespace JLAZ.ElectionUtility.Models;

public class CsvRecord
{
    public long SourceRowNumber { get; set; }
    public string[] Fields { get; set; } = Array.Empty<string>();
}