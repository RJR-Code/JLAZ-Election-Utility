using System.Text;

namespace JLAZ.ElectionUtility.Services;

internal static class FileExportHelper
{
    public static StreamWriter CreateWriter(
        string filePath,
        bool overwriteExisting)
    {
        return new StreamWriter(
            filePath,
            Encoding.UTF8,
            new FileStreamOptions
            {
                Mode = overwriteExisting
                    ? FileMode.Create
                    : FileMode.CreateNew,
                Access = FileAccess.Write,
                Share = FileShare.Read
            });
    }
}