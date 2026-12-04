namespace JLAZ.ElectionUtility.Models;

public class VoterIdSettings
{
    // Basic voter ID settings
    public int IdCount { get; set; } = 60;
    public int IdLength { get; set; } = 16;

    // Permitted characters
    public string AllowedLetters { get; set; } = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    public string AllowedNumbers { get; set; } = "0123456789";

    // Number of active positional rules
    public int PositionalRuleCount { get; set; } = 0;

    // First positional rule
    public int Rule1Position { get; set; } = 1;
    public char? Rule1Character { get; set; }

    // Second positional rule
    public int Rule2Position { get; set; } = 2;
    public char? Rule2Character { get; set; }
}