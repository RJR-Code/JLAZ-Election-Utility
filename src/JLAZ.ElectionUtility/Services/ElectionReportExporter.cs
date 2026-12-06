using JLAZ.ElectionUtility.Models;
using System.IO;
using System.Text;
using System.Globalization;

namespace JLAZ.ElectionUtility.Services;

public static class ElectionReportExporter
{
    // Export detailed administrative election audit
    public static void ExportAuditCsv(
        string filePath,
        ElectionResult result,
        bool overwriteExisting = false)
    {
        FileMode fileMode = overwriteExisting
            ? FileMode.Create
            : FileMode.CreateNew;

        using FileStream stream = new FileStream(
            filePath, fileMode, FileAccess.Write);

        using StreamWriter writer = new StreamWriter(
            stream, Encoding.UTF8);

        writer.WriteLine("CSV Row,Voter ID,Selection,Status,Reasons");

        foreach (BallotValidationResult ballot in result.Ballots)
        {
            string status = ballot.IsValid ? "Validated" : "Flagged";
            string reasons = string.Join("; ", ballot.FlaggingReasons);

            writer.WriteLine(string.Join(",",
                ballot.Ballot.SourceRowNumber.ToString(
                    CultureInfo.InvariantCulture),
                EscapeCsvField(ballot.Ballot.VoterId),
                EscapeCsvField(ballot.Ballot.ElectionSelection),
                EscapeCsvField(status),
                EscapeCsvField(reasons)));
        }
    }

    // Export membership-facing election summary
    public static void ExportSummaryTxt(
        string filePath,
        ElectionResult result,
        bool overwriteExisting = false)
    {
        FileMode fileMode = overwriteExisting
            ? FileMode.Create
            : FileMode.CreateNew;

        using FileStream stream = new FileStream(
            filePath, fileMode, FileAccess.Write);

        using StreamWriter writer = new StreamWriter(
            stream, Encoding.UTF8);

        writer.WriteLine("JLAZ ELECTION RESULTS");
        writer.WriteLine(new string('=', 40));
        writer.WriteLine();

        // Election summary statistics
        writer.WriteLine($"Eligible voters: {result.EligibleVoterCount:N0}");
        writer.WriteLine($"Authorized IDs: {result.AuthorizedIdCount:N0}");
        writer.WriteLine($"Total submissions: {result.TotalSubmissions:N0}");
        writer.WriteLine($"Validated ballots: {result.ValidatedBallotCount:N0}");
        writer.WriteLine($"Flagged ballots: {result.FlaggedBallotCount:N0}");

        string turnout = result.VoterTurnoutPercentage.HasValue
            ? $"{result.VoterTurnoutPercentage.Value:N2}%"
            : "Not available";

        writer.WriteLine($"Voter turnout: {turnout}");
        writer.WriteLine();

        // Election validation status
        writer.WriteLine(result.IsProvisional
            ? "STATUS: PROVISIONAL - Flagged ballots require review."
            : "STATUS: Validation complete - No flagged ballots.");

        writer.WriteLine();

        // Validated vote totals
        writer.WriteLine("VOTE TOTALS");
        writer.WriteLine(new string('-', 40));

        foreach (VoteTotal total in result.VoteTotals)
        {
            writer.WriteLine(
                $"{total.ElectionSelection}: " +
                $"{total.VoteCount:N0} ({total.Percentage:N2}%)");
        }

        if (result.VoteTotals.Count == 0)
        {
            writer.WriteLine("No validated votes.");
        }

        writer.WriteLine();

        // Alphabetized validated voter IDs
        writer.WriteLine("VALIDATED VOTER IDS");
        writer.WriteLine(new string('-', 40));

        foreach (string voterId in result.ValidatedVoterIds)
        {
            writer.WriteLine(voterId);
        }

        if (result.ValidatedVoterIds.Count == 0)
        {
            writer.WriteLine("No validated voter IDs.");
        }
    }

    // Escape CSV fields while preserving original values
    private static string EscapeCsvField(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}