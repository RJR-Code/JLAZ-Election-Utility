using JLAZ.ElectionUtility.Models;

namespace JLAZ.ElectionUtility.Services;

public static class BallotValidator
{
    // Process authorized voter IDs and identify duplicates
    public static OfficialVoterIdResult ProcessOfficialIds(
        IEnumerable<CsvRecord> records)
    {
        OfficialVoterIdResult result = new OfficialVoterIdResult();

        Dictionary<string, List<long>> idRows =
            new Dictionary<string, List<long>>(StringComparer.OrdinalIgnoreCase);

        // Collect voter IDs and their source row numbers
        foreach (CsvRecord record in records)
        {
            if (record.Fields.Length != 1)
            {
                throw new InvalidDataException(
                    "The official voter ID file must contain exactly one column.");
            }

            string voterId = record.Fields[0].Trim();

            if (voterId.Length == 0)
            {
                continue;
            }

            if (!idRows.TryGetValue(voterId, out List<long>? sourceRows))
            {
                sourceRows = new List<long>();
                idRows.Add(voterId, sourceRows);
            }

            sourceRows.Add(record.SourceRowNumber);
        }

        // Identify duplicate official voter IDs
        var duplicates = idRows
            .Where(entry => entry.Value.Count > 1)
            .ToList();

        if (duplicates.Count > 0)
        {
            string duplicateDetails = string.Join(
                Environment.NewLine,
                duplicates.Select(entry =>
                    $"{entry.Key} - Rows {string.Join(", ", entry.Value)}"));

            throw new InvalidDataException(
                "The official voter ID file contains duplicate voter IDs." +
                Environment.NewLine + Environment.NewLine +
                duplicateDetails +
                Environment.NewLine + Environment.NewLine +
                "Please correct the official voter ID file before proceeding.");
        }

        result.AuthorizedIds.UnionWith(idRows.Keys);

        // Require at least one authorized voter ID
        if (result.AuthorizedIds.Count == 0)
        {
            throw new InvalidDataException(
                "The official voter ID file contains no voter IDs.");
        }

        return result;
    }

    // Convert CSV records into ballot submissions using assigned columns
    public static List<BallotSubmission> ProcessSubmissions(
        IEnumerable<CsvRecord> records,
        int voterIdColumnIndex,
        int electionSelectionColumnIndex)
    {
        // Require two distinct, nonnegative column indexes
        if (voterIdColumnIndex < 0 ||
            electionSelectionColumnIndex < 0 ||
            voterIdColumnIndex == electionSelectionColumnIndex)
        {
            throw new ArgumentException(
                "Two distinct columns must be assigned.");
        }

        List<BallotSubmission> submissions = new List<BallotSubmission>();

        foreach (CsvRecord record in records)
        {
            // Ensure the assigned columns exist in the record
            if (voterIdColumnIndex >= record.Fields.Length ||
                electionSelectionColumnIndex >= record.Fields.Length)
            {
                throw new InvalidDataException(
                    $"CSV row {record.SourceRowNumber} is missing an assigned column.");
            }

            submissions.Add(new BallotSubmission
            {
                SourceRowNumber = record.SourceRowNumber,
                VoterId = record.Fields[voterIdColumnIndex],
                ElectionSelection = record.Fields[electionSelectionColumnIndex]
            });
        }

        return submissions;
    }

    // Identify voter IDs appearing in multiple ballot submissions
    public static HashSet<string> FindDuplicateSubmissionIds(
        IEnumerable<BallotSubmission> submissions)
    {
        HashSet<string> seenIds =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        HashSet<string> duplicateIds =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (BallotSubmission submission in submissions)
        {
            string voterId = submission.NormalizedVoterId;

            // Missing IDs are handled separately during validation
            if (voterId.Length == 0)
            {
                continue;
            }

            if (!seenIds.Add(voterId))
            {
                duplicateIds.Add(voterId);
            }
        }

        return duplicateIds;
    }

    // Validate all submitted ballots
    public static List<BallotValidationResult> ValidateBallots(
        IReadOnlyList<BallotSubmission> submissions,
        OfficialVoterIdResult officialIds)
    {
        HashSet<string> duplicateIds =
            FindDuplicateSubmissionIds(submissions);

        return submissions.Select(submission =>
            ValidateBallot(submission, officialIds, duplicateIds))
            .ToList();
    }

    // Validate an individual ballot
    private static BallotValidationResult ValidateBallot(
        BallotSubmission submission,
        OfficialVoterIdResult officialIds,
        HashSet<string> duplicateIds)
    {
        BallotValidationResult result = new BallotValidationResult
        {
            Ballot = submission
        };

        string voterId = submission.NormalizedVoterId;

        if (voterId.Length == 0)
        {
            result.FlaggingReasons.Add("Missing voter ID");
        }
        else if (!officialIds.AuthorizedIds.Contains(voterId))
        {
            result.FlaggingReasons.Add("Unauthorized voter ID");
        }

        if (duplicateIds.Contains(voterId))
        {
            result.FlaggingReasons.Add("Duplicate voter ID");
        }

        if (string.IsNullOrWhiteSpace(submission.ElectionSelection))
        {
            result.FlaggingReasons.Add("Missing election selection");
        }

        return result;
    }
}