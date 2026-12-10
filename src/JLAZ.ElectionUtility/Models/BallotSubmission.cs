namespace JLAZ.ElectionUtility.Models;

public class BallotSubmission
{
    public long SourceRowNumber { get; set; }
    public string VoterId { get; set; } = string.Empty;
    public string ElectionSelection { get; set; } = string.Empty;
    public string NormalizedVoterId => VoterId.Trim();
}