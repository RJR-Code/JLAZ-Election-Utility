namespace JLAZ.ElectionUtility.Models;

public class VoteTotal
{
    public string ElectionSelection { get; init; } = string.Empty;
    public int VoteCount { get; init; }
    public decimal Percentage { get; init; }
}