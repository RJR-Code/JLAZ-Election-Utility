using JLAZ.ElectionUtility.Models;
using JLAZ.ElectionUtility.Services;

namespace JLAZ.ElectionUtility.Tests;

[TestClass]
public class VoterIdGeneratorTests
{
    [TestMethod]
    public void GenerateIds_ReturnsRequestedQuantity()
    {
        // Arrange
        VoterIdSettings settings = new VoterIdSettings
        {
            IdCount = 60
        };

        // Act
        List<string> voterIds =
            VoterIdGenerator.GenerateIds(settings);

        // Assert
        Assert.HasCount(60, voterIds);
    }

    [TestMethod]
    public void GenerateIds_ReturnsUniqueIds()
    {
        // Arrange
        VoterIdSettings settings = new VoterIdSettings
        {
            IdCount = 1000
        };

        // Act
        List<string> voterIds =
            VoterIdGenerator.GenerateIds(settings);

        // Assert
        Assert.HasCount(settings.IdCount, voterIds);
        Assert.HasCount(settings.IdCount, voterIds.Distinct());
    }

    [TestMethod]
    public void GenerateIds_ReturnsCorrectIdLength()
    {
        // Arrange
        VoterIdSettings settings = new VoterIdSettings
        {
            IdLength = 12
        };

        // Act
        List<string> voterIds =
            VoterIdGenerator.GenerateIds(settings);

        // Assert
        Assert.HasCount(settings.IdCount, voterIds);
        Assert.IsTrue(voterIds.All(id =>
            id.Length == settings.IdLength));
    }

    [TestMethod]
    public void GenerateIds_UsesOnlyPermittedCharacters()
    {
        // Arrange
        VoterIdSettings settings = new VoterIdSettings
        {
            AllowedLetters = "ABC",
            AllowedNumbers = "123"
        };

        // Act
        List<string> voterIds =
            VoterIdGenerator.GenerateIds(settings);

        // Assert
        Assert.HasCount(settings.IdCount, voterIds);
        Assert.IsTrue(voterIds.All(id =>
            id.All(character => "ABC123".Contains(character))));
    }

    [TestMethod]
    public void GenerateIds_SatisfiesSinglePositionalRule()
    {
        // Arrange
        VoterIdSettings settings = new VoterIdSettings
        {
            PositionalRuleCount = 1,
            Rule1Position = 3,
            Rule1Character = 'M'
        };

        // Act
        List<string> voterIds =
            VoterIdGenerator.GenerateIds(settings);

        // Assert
        Assert.HasCount(settings.IdCount, voterIds);
        Assert.IsTrue(voterIds.All(id => id[2] == 'M'));
    }

    [TestMethod]
    // Non-cooperative timeout until the generator supports cancellation.
#pragma warning disable MSTEST0045
    [Timeout(5000)]
#pragma warning restore MSTEST0045

    public void GenerateIds_SatisfiesInclusiveOr()
    {
        // Arrange
        VoterIdSettings settings = new VoterIdSettings
        {
            IdCount = 6,
            IdLength = 3,
            AllowedLetters = "A",
            AllowedNumbers = "1",
            PositionalRuleCount = 2,
            Rule1Position = 1,
            Rule1Character = 'A',
            Rule2Position = 2,
            Rule2Character = '1'
        };

        string[] expectedIds =
        {
        "AAA", "AA1", "A1A",
        "A11", "11A", "111"
    };

        // Act
        List<string> voterIds =
            VoterIdGenerator.GenerateIds(settings);

        // Assert
        CollectionAssert.AreEquivalent(expectedIds, voterIds);
    }

    [TestMethod]
    public void GenerateIds_SatisfiesSamePositionDifferentCharacters()
    {
        // Arrange
        VoterIdSettings settings = new VoterIdSettings
        {
            IdCount = 8,
            IdLength = 3,
            AllowedLetters = "A",
            AllowedNumbers = "1",
            PositionalRuleCount = 2,
            Rule1Position = 1,
            Rule1Character = 'A',
            Rule2Position = 1,
            Rule2Character = '1'
        };

        // Act
        List<string> voterIds =
            VoterIdGenerator.GenerateIds(settings);

        // Assert
        Assert.HasCount(8, voterIds.Distinct());
    }

    [TestMethod]
    public void ValidateSettings_RejectsCapacityExceeded()
    {
        // Arrange
        VoterIdSettings settings = new VoterIdSettings
        {
            IdCount = 9,
            IdLength = 3,
            AllowedLetters = "A",
            AllowedNumbers = "1"
        };

        // Act
        List<string> errors =
            VoterIdSettingsValidator.ValidateSettings(settings);

        // Assert
        CollectionAssert.Contains(
            errors,
            "The current settings allow only 8 unique IDs.");
    }

    [TestMethod]
    public void ValidateSettings_IdenticalRulesDoNotDoubleCapacity()
    {
        // Arrange
        VoterIdSettings settings = new VoterIdSettings
        {
            IdCount = 5,
            IdLength = 3,
            AllowedLetters = "A",
            AllowedNumbers = "1",
            PositionalRuleCount = 2,
            Rule1Position = 1,
            Rule1Character = 'A',
            Rule2Position = 1,
            Rule2Character = 'A'
        };

        // Act
        List<string> errors =
            VoterIdSettingsValidator.ValidateSettings(settings);

        // Assert
        CollectionAssert.Contains(
            errors,
            "The current settings allow only 4 unique IDs.");
    }

    [TestMethod]
    [DataRow(0, 16, 0, "The number of IDs must be between 1 and 10,000.")]
    [DataRow(10001, 16, 0, "The number of IDs must be between 1 and 10,000.")]
    [DataRow(60, 2, 0, "ID length must be between 3 and 64 characters.")]
    [DataRow(60, 65, 0, "ID length must be between 3 and 64 characters.")]
    [DataRow(60, 16, -1, "The number of positional rules must be between 0 and 2.")]
    [DataRow(60, 16, 3, "The number of positional rules must be between 0 and 2.")]
    public void ValidateSettings_RejectsInvalidNumericLimits(
    int idCount,
    int idLength,
    int ruleCount,
    string expectedError)
    {
        // Arrange
        VoterIdSettings settings = new VoterIdSettings
        {
            IdCount = idCount,
            IdLength = idLength,
            PositionalRuleCount = ruleCount
        };

        // Act
        List<string> errors =
            VoterIdSettingsValidator.ValidateSettings(settings);

        // Assert
        CollectionAssert.Contains(errors, expectedError);
    }

    [TestMethod]
    [DataRow("", "123", "At least one letter must be permitted.")]
    [DataRow("ABC", "", "At least one number must be permitted.")]
    [DataRow("ABa", "123", "Allowed letters must contain only uppercase letters A-Z.")]
    [DataRow("ABC", "12A", "Allowed numbers must contain only digits 0-9.")]
    [DataRow("AAB", "123", "Allowed letters must not contain duplicate characters.")]
    [DataRow("ABC", "112", "Allowed numbers must not contain duplicate characters.")]
    public void ValidateSettings_RejectsInvalidCharacterSets(
    string letters,
    string numbers,
    string expectedError)
    {
        // Arrange
        VoterIdSettings settings = new VoterIdSettings
        {
            AllowedLetters = letters,
            AllowedNumbers = numbers
        };

        // Act
        List<string> errors =
            VoterIdSettingsValidator.ValidateSettings(settings);

        // Assert
        CollectionAssert.Contains(errors, expectedError);
    }

    [TestMethod]
    [DataRow(1, 0, "A", "Rule 1 position is outside the ID length.")]
    [DataRow(2, 17, "A", "Rule 2 position is outside the ID length.")]
    [DataRow(1, 1, "", "Rule 1 requires a character.")]
    [DataRow(2, 2, "", "Rule 2 requires a character.")]
    [DataRow(1, 1, "@", "Rule 1 character is not a permitted character.")]
    [DataRow(2, 2, "@", "Rule 2 character is not a permitted character.")]
    public void ValidateSettings_RejectsInvalidPositionalRules(
    int ruleNumber,
    int position,
    string character,
    string expectedError)
    {
        // Arrange
        VoterIdSettings settings = new VoterIdSettings
        {
            PositionalRuleCount = ruleNumber,
            Rule1Character = 'A',
            Rule2Character = 'A'
        };

        char? ruleCharacter = character.Length == 1
            ? character[0]
            : null;

        if (ruleNumber == 1)
        {
            settings.Rule1Position = position;
            settings.Rule1Character = ruleCharacter;
        }
        else
        {
            settings.Rule2Position = position;
            settings.Rule2Character = ruleCharacter;
        }

        // Act
        List<string> errors =
            VoterIdSettingsValidator.ValidateSettings(settings);

        // Assert
        CollectionAssert.Contains(errors, expectedError);
    }
}