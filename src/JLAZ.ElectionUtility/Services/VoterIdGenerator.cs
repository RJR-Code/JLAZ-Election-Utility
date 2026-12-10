using JLAZ.ElectionUtility.Models;
using System.Security.Cryptography;


namespace JLAZ.ElectionUtility.Services;

public static class VoterIdGenerator
{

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
        List<string> errors = VoterIdSettingsValidator.ValidateSettings(settings);

        if (errors.Count > 0)
        {
            throw new ArgumentException(string.Join(Environment.NewLine, errors));
        }

        string allowedCharacters = settings.AllowedCharacters;

        // Store unique voter IDs
        HashSet<string> generatedIds = new HashSet<string>();

        while (generatedIds.Count < settings.IdCount)
        {
            string voterId = RandomNumberGenerator.GetString(
                allowedCharacters, settings.IdLength);

            if (SatisfiesPositionalRules(voterId, settings))
            {
                generatedIds.Add(voterId);
            }
        }

        return generatedIds.ToList();
    }
}