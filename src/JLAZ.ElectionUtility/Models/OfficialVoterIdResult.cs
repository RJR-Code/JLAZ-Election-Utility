namespace JLAZ.ElectionUtility.Models;

public class OfficialVoterIdResult
{
    public HashSet<string> AuthorizedIds { get; } =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase);
}