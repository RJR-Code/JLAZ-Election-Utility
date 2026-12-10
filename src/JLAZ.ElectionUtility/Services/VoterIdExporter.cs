namespace JLAZ.ElectionUtility.Services;

public static class VoterIdExporter
{
    // Export generated voter IDs to a CSV file
    public static void ExportCsv(
        string filePath,
        IEnumerable<string> voterIds,
        bool overwriteExisting = false)
    {
        using StreamWriter writer =
            FileExportHelper.CreateWriter(filePath, overwriteExisting);

        writer.WriteLine("code");

        foreach (string voterId in voterIds)
        {
            writer.WriteLine(voterId);
        }
    }
}