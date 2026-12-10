using System.Numerics;
using JLAZ.ElectionUtility.Models;
using System.Security.Cryptography;


namespace JLAZ.ElectionUtility.Services;

public class VoterIdGenerator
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

        // Validate allowed letters
        foreach (char character in settings.AllowedLetters)
        {
            if (character < 'A' || character > 'Z')
            {
                errors.Add("Allowed letters must contain only uppercase letters A-Z.");
                break;
            }
        }

        // Validate allowed numbers
        foreach (char character in settings.AllowedNumbers)
        {
            if (character < '0' || character > '9')
            {
                errors.Add("Allowed numbers must contain only digits 0-9.");
                break;
            }
        }
        // Check for empty character sets
        if (settings.AllowedLetters.Length == 0)
        {
            errors.Add("At least one letter must be permitted.");
        }

        if (settings.AllowedNumbers.Length == 0)
        {
            errors.Add("At least one number must be permitted.");
        }

        // Check for duplicate characters
        if (settings.AllowedLetters.Distinct().Count() != settings.AllowedLetters.Length)
        {
            errors.Add("Allowed letters must not contain duplicate characters.");
        }

        if (settings.AllowedNumbers.Distinct().Count() != settings.AllowedNumbers.Length)
        {
            errors.Add("Allowed numbers must not contain duplicate characters.");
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

        // Combine the permitted letters and numbers
        string allowedCharacters = settings.AllowedLetters + settings.AllowedNumbers;

        // Validate the first positional rule
        if (settings.PositionalRuleCount >= 1)
        {
            if (settings.Rule1Position < 1 || settings.Rule1Position > settings.IdLength)
            {
                errors.Add("Rule 1 position is outside the ID length.");
            }

            if (!settings.Rule1Character.HasValue)
            {
                errors.Add("Rule 1 requires a character.");
            }
            else if (!allowedCharacters.Contains(settings.Rule1Character.Value))
            {
                errors.Add("Rule 1 character is not a permitted character.");
            }
        }

        // Validate the second positional rule
        if (settings.PositionalRuleCount == 2)
        {
            if (settings.Rule2Position < 1 || settings.Rule2Position > settings.IdLength)
            {
                errors.Add("Rule 2 position is outside the ID length.");
            }

            if (!settings.Rule2Character.HasValue)
            {
                errors.Add("Rule 2 requires a character.");
            }
            else if (!allowedCharacters.Contains(settings.Rule2Character.Value))
            {
                errors.Add("Rule 2 character is not a permitted character.");
            }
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

    // Calculate the maximum number of possible unique IDs
    private static BigInteger CalculateCapacity(VoterIdSettings settings)
    {
        int characterCount =
            settings.AllowedLetters.Length + settings.AllowedNumbers.Length;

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

    // Generate a random voter ID from permitted characters
    // Using RandomNumberGenerator for secure random number generation instead of standard Random class.
    // It's not really necessary for this use case, but it's a good practice for security.
    private static string GenerateRandomId(string allowedCharacters, int idLength)
    {
        char[] idCharacters = new char[idLength];

        for (int i = 0; i < idLength; i++)
        {
            int randomIndex = RandomNumberGenerator.GetInt32(allowedCharacters.Length);
            idCharacters[i] = allowedCharacters[randomIndex];
        }

        return new string(idCharacters);
    }

    // To avoid bias, we'll generate the id's then see if they fit the positional rules.
    // Check whether a generated ID satisfies the positional rules
    private static bool SatisfiesPositionalRules(string voterId, VoterIdSettings settings)
    {
        // No positional rules to satisfy
        if (settings.PositionalRuleCount == 0)
        {
            return true;
        }

        // Check the first positional rule
        bool rule1Satisfied =
            voterId[settings.Rule1Position - 1] == settings.Rule1Character;

        if (settings.PositionalRuleCount == 1)
        {
            return rule1Satisfied;
        }

        // Check the second positional rule
        bool rule2Satisfied =
            voterId[settings.Rule2Position - 1] == settings.Rule2Character;

        // Inclusive OR: either rule or both may be satisfied
        return rule1Satisfied || rule2Satisfied;
    }

    // Generate a complete set of unique voter IDs
    public static List<string> GenerateIds(VoterIdSettings settings)
    {
        // Validate settings before generating IDs
        List<string> errors = ValidateSettings(settings);

        if (errors.Count > 0)
        {
            throw new ArgumentException(string.Join(Environment.NewLine, errors));
        }

        // Combine the permitted character sets
        string allowedCharacters =
            settings.AllowedLetters + settings.AllowedNumbers;

        // Store unique voter IDs
        HashSet<string> generatedIds = new HashSet<string>();

        while (generatedIds.Count < settings.IdCount)
        {
            string voterId = GenerateRandomId(
                allowedCharacters, settings.IdLength);

            if (SatisfiesPositionalRules(voterId, settings))
            {
                generatedIds.Add(voterId);
            }
        }

        return generatedIds.ToList();
    }
}