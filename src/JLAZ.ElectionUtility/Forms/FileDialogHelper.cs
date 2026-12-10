using System.IO;
using System.Linq;

namespace JLAZ.ElectionUtility.Forms;

internal static class FileDialogHelper
{
    // Handle shared file export operations
    internal static void ExportFile(
        Control owner,
        string title,
        string filter,
        string fileName,
        string extension,
        string successMessage,
        Action<string, bool> exportMethod,
        params string[] protectedPaths)
    {
        IWin32Window dialogOwner = (IWin32Window?)owner.FindForm() ?? owner;

        using SaveFileDialog dialog = new SaveFileDialog
        {
            Title = title,
            Filter = filter,
            FileName = fileName,
            DefaultExt = extension,
            AddExtension = true,
            OverwritePrompt = false
        };

        if (dialog.ShowDialog(dialogOwner) != DialogResult.OK)
        {
            return;
        }

        try
        {
            string exportPath = Path.GetFullPath(dialog.FileName);

            // Protect original election input files
            if (protectedPaths.Any(path => string.Equals(
                exportPath,
                Path.GetFullPath(path),
                StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(
                    dialogOwner,
                    "An original election input file cannot be overwritten.",
                    "Protected Election File",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            bool overwriteExisting = File.Exists(exportPath);

            if (overwriteExisting &&
                MessageBox.Show(
                    dialogOwner,
                    "This file already exists. Do you want to replace it?",
                    "Confirm Overwrite",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            exportMethod(exportPath, overwriteExisting);

            MessageBox.Show(
                dialogOwner,
                successMessage,
                "Export Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is ArgumentException ||
            ex is NotSupportedException)
        {
            MessageBox.Show(
                dialogOwner,
                ex.Message,
                "Export Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // Display a CSV file selection dialog
    internal static string? SelectCsvFile(Control owner, string title)
    {
        IWin32Window dialogOwner = (IWin32Window?)owner.FindForm() ?? owner;

        using OpenFileDialog dialog = new OpenFileDialog
        {
            Title = title,
            Filter = "CSV files (*.csv)|*.csv",
            CheckFileExists = true
        };

        return dialog.ShowDialog(dialogOwner) == DialogResult.OK
            ? dialog.FileName
            : null;
    }
}
