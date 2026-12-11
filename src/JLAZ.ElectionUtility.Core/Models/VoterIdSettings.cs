namespace JLAZ.ElectionUtility.Models;

public class VoterIdSettings
{
    // Configuration limits
    public const int MinIdCount = 1;
    public const int MaxIdCount = 10000;
    public const int MinIdLength = 3;
    public const int MaxIdLength = 64;
    public const int MinPositionalRuleCount = 0;
    public const int MaxPositionalRuleCount = 2;

    // Default configuration
    public const int DefaultIdCount = 60;
    public const int DefaultIdLength = 16;
    public const string DefaultAllowedLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    public const string DefaultAllowedNumbers = "0123456789";
    public const int DefaultPositionalRuleCount = 0;
    public const int DefaultRule1Position = 1;
    public const int DefaultRule2Position = 2;

    // Basic voter ID settings
    public int IdCount { get; set; } = DefaultIdCount;
    public int IdLength { get; set; } = DefaultIdLength;

    // Permitted characters
    public string AllowedLetters { get; set; } = DefaultAllowedLetters;
    public string AllowedNumbers { get; set; } = DefaultAllowedNumbers;
    public string AllowedCharacters => AllowedLetters + AllowedNumbers;

    // Number of active positional rules
    public int PositionalRuleCount { get; set; } = DefaultPositionalRuleCount;

    // First positional rule
    public int Rule1Position { get; set; } = DefaultRule1Position;
    public char? Rule1Character { get; set; }

    // Second positional rule
    public int Rule2Position { get; set; } = DefaultRule2Position;
    public char? Rule2Character { get; set; }
}