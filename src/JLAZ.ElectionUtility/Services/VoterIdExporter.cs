using System.IO;
using System.Text;

namespace JLAZ.ElectionUtility.Services;

public class VoterIdExporter
{
    // Export generated voter IDs to a CSV file
    public static void ExportCsv(
        string filePath,
        IEnumerable<string> voterIds,
        bool overwriteExisting = false)
    {
        // Protect existing files unless overwriting is authorized
        FileMode fileMode = overwriteExisting
            ? FileMode.Create
            : FileMode.CreateNew;

        using FileStream stream = new FileStream(filePath, fileMode);
        using StreamWriter writer = new StreamWriter(stream, Encoding.UTF8);

        // Write CSV header
        writer.WriteLine("code");

        // Write one voter ID per row
        foreach (string voterId in voterIds)
        {
            writer.WriteLine(voterId);
        }
    }
}