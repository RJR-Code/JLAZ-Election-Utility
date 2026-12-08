using JLAZ.ElectionUtility.Models;
using JLAZ.ElectionUtility.Services;

namespace JLAZ.ElectionUtility.Tests;

[TestClass]
public class BallotValidatorTests
{
    private static OfficialVoterIdResult CreateOfficialIds()
    {
        OfficialVoterIdResult officialIds =
            new OfficialVoterIdResult();

        officialIds.AuthorizedIds.Add("ABC123");
        officialIds.AuthorizedIds.Add("DEF456");

        return officialIds;
    }

    [TestMethod]
    [DataRow("ABC123")]
    [DataRow("abc123")]
    [DataRow(" ABC123 ")]
    public void ValidateBallots_AcceptsAuthorizedIds(string voterId)
    {
        // Arrange
        OfficialVoterIdResult officialIds = CreateOfficialIds();

        List<BallotSubmission> submissions = new List<BallotSubmission>
        {
            new BallotSubmission
            {
                SourceRowNumber = 2,
                VoterId = voterId,
                ElectionSelection = "Candidate A"
            }
        };

        // Act
        List<BallotValidationResult> results =
            BallotValidator.ValidateBallots(submissions, officialIds);

        // Assert
        Assert.HasCount(1, results);
        Assert.IsTrue(results[0].IsValid);
        Assert.AreEqual(voterId, results[0].Ballot.VoterId);
    }

    [TestMethod]
    [DataRow("", "Candidate A", "Missing voter ID")]
    [DataRow("   ", "Candidate A", "Missing voter ID")]
    [DataRow("XYZ999", "Candidate A", "Unauthorized voter ID")]
    [DataRow("ABC123", "", "Missing election selection")]
    [DataRow("ABC123", "   ", "Missing election selection")]
    public void ValidateBallots_FlagsInvalidSubmissions(
        string voterId,
        string selection,
        string expectedReason)
    {
        // Arrange
        OfficialVoterIdResult officialIds = CreateOfficialIds();

        List<BallotSubmission> submissions = new List<BallotSubmission>
        {
            new BallotSubmission
            {
                SourceRowNumber = 2,
                VoterId = voterId,
                ElectionSelection = selection
            }
        };

        // Act
        List<BallotValidationResult> results =
            BallotValidator.ValidateBallots(submissions, officialIds);

        // Assert
        Assert.HasCount(1, results);
        Assert.IsFalse(results[0].IsValid);
        Assert.HasCount(1, results[0].FlaggingReasons);

        CollectionAssert.Contains(
            results[0].FlaggingReasons, expectedReason);
    }

    [TestMethod]
    [DataRow("ABC123")]
    [DataRow(" abc123 ")]
    public void ValidateBallots_FlagsAllDuplicateSubmissions(
    string duplicateId)
    {
        // Arrange
        OfficialVoterIdResult officialIds = CreateOfficialIds();

        List<BallotSubmission> submissions = new List<BallotSubmission>
    {
        new BallotSubmission
        {
            SourceRowNumber = 2,
            VoterId = "ABC123",
            ElectionSelection = "Candidate A"
        },
        new BallotSubmission
        {
            SourceRowNumber = 3,
            VoterId = duplicateId,
            ElectionSelection = "Candidate B"
        },
        new BallotSubmission
        {
            SourceRowNumber = 4,
            VoterId = "DEF456",
            ElectionSelection = "Candidate A"
        }
    };

        // Act
        List<BallotValidationResult> results =
            BallotValidator.ValidateBallots(submissions, officialIds);

        // Assert
        Assert.HasCount(3, results);

        for (int i = 0; i < 2; i++)
        {
            Assert.IsFalse(results[i].IsValid);
            Assert.HasCount(1, results[i].FlaggingReasons);

            CollectionAssert.Contains(
                results[i].FlaggingReasons, "Duplicate voter ID");
        }

        Assert.IsTrue(results[2].IsValid);
    }

    [TestMethod]
    public void ValidateBallots_RecordsAllApplicableFlaggingReasons()
    {
        // Arrange
        OfficialVoterIdResult officialIds = CreateOfficialIds();

        List<BallotSubmission> submissions = new List<BallotSubmission>
    {
        new BallotSubmission
        {
            SourceRowNumber = 2,
            VoterId = "XYZ999",
            ElectionSelection = ""
        },
        new BallotSubmission
        {
            SourceRowNumber = 3,
            VoterId = "XYZ999",
            ElectionSelection = "Candidate A"
        }
    };

        // Act
        List<BallotValidationResult> results =
            BallotValidator.ValidateBallots(submissions, officialIds);

        // Assert
        Assert.HasCount(2, results);

        CollectionAssert.AreEquivalent(
            new string[]
            {
            "Unauthorized voter ID",
            "Duplicate voter ID",
            "Missing election selection"
            },
            results[0].FlaggingReasons);

        CollectionAssert.AreEquivalent(
            new string[]
            {
            "Unauthorized voter ID",
            "Duplicate voter ID"
            },
            results[1].FlaggingReasons);
    }

    private static CsvRecord CreateRecord(
    long rowNumber, params string[] fields)
    {
        return new CsvRecord
        {
            SourceRowNumber = rowNumber,
            Fields = fields
        };
    }

    [TestMethod]
    public void ProcessOfficialIds_ReturnsAuthorizedIds()
    {
        // Arrange
        CsvRecord[] records =
        {
        CreateRecord(2, " ABC123 "),
        CreateRecord(3, "DEF456"),
        CreateRecord(4, "   ")
    };

        // Act
        OfficialVoterIdResult result =
            BallotValidator.ProcessOfficialIds(records);

        // Assert
        Assert.HasCount(2, result.AuthorizedIds);
        Assert.Contains("ABC123", result.AuthorizedIds);
        Assert.Contains("def456", result.AuthorizedIds);
        Assert.IsFalse(result.HasDuplicates);
    }

    [TestMethod]
    [DataRow("ABC123")]
    [DataRow(" abc123 ")]
    public void ProcessOfficialIds_RejectsDuplicateIds(
        string duplicateId)
    {
        // Arrange
        CsvRecord[] records =
        {
        CreateRecord(2, "ABC123"),
        CreateRecord(3, duplicateId)
    };

        // Act and Assert
        InvalidDataException exception =
            Assert.ThrowsExactly<InvalidDataException>(
                () => BallotValidator.ProcessOfficialIds(records));

        Assert.Contains(
            "The official voter ID file contains duplicate voter IDs.",
            exception.Message);

        Assert.Contains("ABC123 - Rows 2, 3", exception.Message);
    }

    [TestMethod]
    public void ProcessOfficialIds_RejectsMissingIds()
    {
        // Arrange
        CsvRecord[] records =
        {
        CreateRecord(2, ""),
        CreateRecord(3, "   ")
    };

        // Act and Assert
        InvalidDataException exception =
            Assert.ThrowsExactly<InvalidDataException>(
                () => BallotValidator.ProcessOfficialIds(records));

        Assert.AreEqual(
            "The official voter ID file contains no voter IDs.",
            exception.Message);
    }

    [TestMethod]
    public void ProcessOfficialIds_RejectsMultipleColumns()
    {
        // Arrange
        CsvRecord[] records =
        {
        CreateRecord(2, "ABC123", "Unexpected field")
    };

        // Act and Assert
        InvalidDataException exception =
            Assert.ThrowsExactly<InvalidDataException>(
                () => BallotValidator.ProcessOfficialIds(records));

        Assert.AreEqual(
            "The official voter ID file must contain exactly one column.",
            exception.Message);
    }
}