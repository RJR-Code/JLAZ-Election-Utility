namespace JLAZ.ElectionUtility.Models;

public class BallotValidationResult
{
    public BallotSubmission Ballot { get; set; } = new BallotSubmission();
    public List<string> FlaggingReasons { get; } = new List<string>();

    // A ballot is valid when no validation failures are recorded
    public bool IsValid => FlaggingReasons.Count == 0;
}