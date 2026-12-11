using JLAZ.ElectionUtility.Models;

namespace JLAZ.ElectionUtility.Services;

public static class ElectionCalculator
{
    // Calculate election results from validated ballot data
    public static ElectionResult CalculateResults(
        IReadOnlyList<BallotValidationResult> ballots,
        int eligibleVoterCount,
        int authorizedIdCount)
    {
        // Collect validated ballots for election calculations
        List<BallotValidationResult> validatedBallots = ballots
            .Where(ballot => ballot.IsValid)
            .ToList();

        int validatedBallotCount = validatedBallots.Count;

        // Calculate voter turnout when the denominator is valid
        decimal? voterTurnoutPercentage = eligibleVoterCount > 0
            ? (decimal)validatedBallotCount / eligibleVoterCount * 100
            : null;

        // Calculate vote totals and percentages for each selection
        List<VoteTotal> voteTotals = validatedBallots
            .GroupBy(ballot => ballot.Ballot.ElectionSelection,
                StringComparer.Ordinal)
            .Select(group => new VoteTotal
            {
                ElectionSelection = group.Key,
                VoteCount = group.Count(),
                Percentage = (decimal)group.Count() / validatedBallotCount * 100
            })
            .OrderByDescending(total => total.VoteCount)
            .ToList();

        // Collect and alphabetize validated voter IDs
        List<string> validatedVoterIds = validatedBallots
            .Select(ballot => ballot.Ballot.NormalizedVoterId)
            .OrderBy(voterId => voterId, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new ElectionResult
        {
            EligibleVoterCount = eligibleVoterCount,
            AuthorizedIdCount = authorizedIdCount,
            Ballots = ballots,
            VoteTotals = voteTotals,
            ValidatedVoterIds = validatedVoterIds,
            VoterTurnoutPercentage = voterTurnoutPercentage
        };
    }
}