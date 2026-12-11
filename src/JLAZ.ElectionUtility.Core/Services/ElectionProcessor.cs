using JLAZ.ElectionUtility.Models;

namespace JLAZ.ElectionUtility.Services;

public static class ElectionProcessor
{
    public static ElectionResult ProcessElection(
        string officialIdsFilePath,
        string submissionsFilePath,
        IEnumerable<string> expectedSubmissionHeaders,
        int voterIdColumnIndex,
        int electionSelectionColumnIndex,
        int eligibleVoterCount)
    {
        // Import and verify official voter ID records
        List<CsvRecord> officialRecords = CsvImporter.ReadRecords(
            officialIdsFilePath, out string[] officialHeaders);

        if (officialHeaders.Length != 1)
        {
            throw new InvalidDataException(
                "The official voter ID file must contain exactly one column.");
        }

        OfficialVoterIdResult officialIds =
            BallotValidator.ProcessOfficialIds(officialRecords);

        // Import election submission records
        List<CsvRecord> submissionRecords = CsvImporter.ReadRecords(
            submissionsFilePath, out string[] submissionHeaders);

        // Verify column headers have not changed since assignment
        if (!expectedSubmissionHeaders.SequenceEqual(
            submissionHeaders, StringComparer.Ordinal))
        {
            throw new InvalidDataException(
                "The election submission column headers have changed. " +
                "Please select the file again and reassign the columns.");
        }

        List<BallotSubmission> submissions =
            BallotValidator.ProcessSubmissions(
                submissionRecords,
                voterIdColumnIndex,
                electionSelectionColumnIndex);

        List<BallotValidationResult> results =
            BallotValidator.ValidateBallots(submissions, officialIds);

        return ElectionCalculator.CalculateResults(
            results,
            eligibleVoterCount,
            officialIds.AuthorizedIds.Count);
    }
}