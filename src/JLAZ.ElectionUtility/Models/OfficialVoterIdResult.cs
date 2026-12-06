namespace JLAZ.ElectionUtility.Models;

public class OfficialVoterIdResult
{
    public HashSet<string> AuthorizedIds { get; } =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, List<long>> DuplicateIds { get; } =
        new Dictionary<string, List<long>>(StringComparer.OrdinalIgnoreCase);

    public bool HasDuplicates => DuplicateIds.Count > 0;
}