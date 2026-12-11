using CsvHelper;
using JLAZ.ElectionUtility.Models;

namespace JLAZ.ElectionUtility.Services;

public static class CsvImporter
{
    // Read column headers from a CSV file
    public static string[] ReadHeaders(string filePath)
    {
        using CsvReader csv = CsvReader.FromFile(filePath, CreateConfiguration());

        return ReadHeaderRecord(csv);
    }

    // Read nonblank records from a CSV file
    public static List<CsvRecord> ReadRecords(string filePath)
    {
        return ReadRecords(filePath, out _);
    }

    // Read nonblank records and return their associated column headers
    public static List<CsvRecord> ReadRecords(
        string filePath,
        out string[] headers)
    {
        using CsvReader csv = CsvReader.FromFile(filePath, CreateConfiguration());
        headers = ReadHeaderRecord(csv);
        
        List<CsvRecord> records = new List<CsvRecord>();

        // Read each record following the header
        while (csv.Read())
        {
            string[] fields = new string[csv.FieldCount];

            // Read each field in the current record
            for (int i = 0; i < fields.Length; i++)
            {
                fields[i] = csv.GetString(i);
            }

            // Ignore completely blank records
            if (fields.All(string.IsNullOrWhiteSpace))
            {
                continue;
            }

            // Check for inconsistent column counts
            if (fields.Length != headers.Length)
            {
                throw new InvalidDataException(
                    $"CSV row {csv.LineNumber} contains {fields.Length} fields. " +
                    $"Expected {headers.Length} fields.");
            }

            records.Add(new CsvRecord
            {
                SourceRowNumber = csv.LineNumber,
                Fields = fields
            });
        }

        return records;
    }

    // Create shared CSV parsing configuration
    private static CsvReaderOptions CreateConfiguration()
    {
        return new CsvReaderOptions
        {
            HasHeader = true,
            SkipEmptyLines = true,
            TrackLineNumbers = true,
            Separator = ',',
            MalformedData = CsvMalformedDataHandling.Throw
        };
    }

    // Read and return the CSV header record
    private static string[] ReadHeaderRecord(CsvReader csv)
    {
        string[] headers = csv.Headers.ToArray();

        // Reject missing headers
        if (headers.Length == 0 || headers.All(string.IsNullOrWhiteSpace))
        {
            throw new InvalidDataException("The CSV file has no headers.");
        }

        // Reject unnamed columns
        if (headers.Any(string.IsNullOrWhiteSpace))
        {
            throw new InvalidDataException("The CSV file contains unnamed columns.");
        }

        // Reject duplicate column names
        if (headers.Select(header => header.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase).Count() != headers.Length)
        {
            throw new InvalidDataException("The CSV file contains duplicate column names.");
        }

        return headers;
    }
}