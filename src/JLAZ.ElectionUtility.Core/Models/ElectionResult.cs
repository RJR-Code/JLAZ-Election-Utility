namespace JLAZ.ElectionUtility.Models;

public class ElectionResult
{
    public int EligibleVoterCount { get; init; }
    public int AuthorizedIdCount { get; init; }

    public IReadOnlyList<BallotValidationResult> Ballots { get; init; } =
        Array.Empty<BallotValidationResult>();

    public IReadOnlyList<VoteTotal> VoteTotals { get; init; } =
        Array.Empty<VoteTotal>();

    public IReadOnlyList<string> ValidatedVoterIds { get; init; } =
        Array.Empty<string>();

    public decimal? VoterTurnoutPercentage { get; init; }

    public int TotalSubmissions => Ballots.Count;
    public int ValidatedBallotCount => Ballots.Count(ballot => ballot.IsValid);
    public int FlaggedBallotCount => TotalSubmissions - ValidatedBallotCount;

    public bool IsProvisional => FlaggedBallotCount > 0;
}