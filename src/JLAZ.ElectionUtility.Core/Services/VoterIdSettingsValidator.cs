using System.Numerics;
using JLAZ.ElectionUtility.Models;

namespace JLAZ.ElectionUtility.Services;

public static class VoterIdSettingsValidator
{
    public static List<string> ValidateSettings(VoterIdSettings settings)
    {
        List<string> errors = new List<string>();

        // Validate ID count
        if (settings.IdCount < VoterIdSettings.MinIdCount ||
            settings.IdCount > VoterIdSettings.MaxIdCount)
        {
            errors.Add(FormattableString.Invariant(
                $"The number of IDs must be between {VoterIdSettings.MinIdCount:N0} and {VoterIdSettings.MaxIdCount:N0}."));
        }

        // Validate ID length
        if (settings.IdLength < VoterIdSettings.MinIdLength ||
            settings.IdLength > VoterIdSettings.MaxIdLength)
        {
            errors.Add(
                $"ID length must be between {VoterIdSettings.MinIdLength} " +
                $"and {VoterIdSettings.MaxIdLength} characters.");
        }

        // Define character sets and their validation requirements
        var characterSets = new[]
        {
    (Characters: settings.AllowedLetters, Name: "letter",
        Min: 'A', Max: 'Z', Description: "uppercase letters A-Z"),
    (Characters: settings.AllowedNumbers, Name: "number",
        Min: '0', Max: '9', Description: "digits 0-9")
};

        // Check for invalid characters
        foreach (var set in characterSets)
        {
            if (set.Characters.Any(c => c < set.Min || c > set.Max))
            {
                errors.Add($"Allowed {set.Name}s must contain only {set.Description}.");
            }
        }

        // Check for empty character sets
        foreach (var set in characterSets)
        {
            if (set.Characters.Length == 0)
            {
                errors.Add($"At least one {set.Name} must be permitted.");
            }
        }

        // Check for duplicate characters
        foreach (var set in characterSets)
        {
            if (set.Characters.Distinct().Count() != set.Characters.Length)
            {
                errors.Add($"Allowed {set.Name}s must not contain duplicate characters.");
            }
        }

        // Validate the number of positional rules
        if (settings.PositionalRuleCount < VoterIdSettings.MinPositionalRuleCount ||
            settings.PositionalRuleCount > VoterIdSettings.MaxPositionalRuleCount)
        {
            errors.Add(
                $"The number of positional rules must be between " +
                $"{VoterIdSettings.MinPositionalRuleCount} and " +
                $"{VoterIdSettings.MaxPositionalRuleCount}.");
        }

        string allowedCharacters = settings.AllowedCharacters;

        // Validate active positional rules
        if (settings.PositionalRuleCount >= 1)
        {
            ValidatePositionalRule(1, settings.Rule1Position,
                settings.Rule1Character, settings.IdLength,
                allowedCharacters, errors);
        }

        if (settings.PositionalRuleCount == 2)
        {
            ValidatePositionalRule(2, settings.Rule2Position,
                settings.Rule2Character, settings.IdLength,
                allowedCharacters, errors);
        }

        // Check whether enough unique IDs are possible
        // Only calculate capacity if all other settings are valid
        if (errors.Count == 0)
        {
            BigInteger capacity = CalculateCapacity(settings);

            if (capacity < settings.IdCount)
            {
                errors.Add($"The current settings allow only {capacity:N0} unique IDs.");
            }
        }

        return errors;
    }

    private static void ValidatePositionalRule(
        int ruleNumber,
        int position,
        char? character,
        int idLength,
        string allowedCharacters,
        List<string> errors)
    {
        if (position < 1 || position > idLength)
        {
            errors.Add($"Rule {ruleNumber} position is outside the ID length.");
        }

        if (!character.HasValue)
        {
            errors.Add($"Rule {ruleNumber} requires a character.");
        }
        else if (!allowedCharacters.Contains(character.Value))
        {
            errors.Add($"Rule {ruleNumber} character is not a permitted character.");
        }
    }

    // Calculate the maximum number of possible unique IDs
    private static BigInteger CalculateCapacity(VoterIdSettings settings)
    {
        int characterCount = settings.AllowedCharacters.Length;

        // No positional rules
        if (settings.PositionalRuleCount == 0)
        {
            return BigInteger.Pow(characterCount, settings.IdLength);
        }

        // Possible IDs with one fixed character
        BigInteger singleRuleCapacity =
            BigInteger.Pow(characterCount, settings.IdLength - 1);

        // One positional rule
        if (settings.PositionalRuleCount == 1)
        {
            return singleRuleCapacity;
        }

        // Two rules referencing the same position
        if (settings.Rule1Position == settings.Rule2Position)
        {
            if (settings.Rule1Character == settings.Rule2Character)
            {
                return singleRuleCapacity;
            }

            return singleRuleCapacity * 2;
        }

        // Two rules referencing different positions
        BigInteger overlap =
            BigInteger.Pow(characterCount, settings.IdLength - 2);

        return (singleRuleCapacity * 2) - overlap;
    }
}