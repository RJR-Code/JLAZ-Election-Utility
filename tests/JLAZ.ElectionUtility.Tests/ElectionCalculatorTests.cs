using JLAZ.ElectionUtility.Models;
using JLAZ.ElectionUtility.Services;

namespace JLAZ.ElectionUtility.Tests;

[TestClass]
public class ElectionCalculatorTests
{
    private static BallotValidationResult CreateBallot(
        string voterId,
        string selection,
        bool isValid = true)
    {
        BallotValidationResult result = new BallotValidationResult
        {
            Ballot = new BallotSubmission
            {
                VoterId = voterId,
                ElectionSelection = selection
            }
        };

        if (!isValid)
        {
            result.FlaggingReasons.Add("Unauthorized voter ID");
        }

        return result;
    }

    [TestMethod]
    public void CalculateResults_ProducesCorrectElectionStatistics()
    {
        // Arrange
        BallotValidationResult[] ballots =
        {
            CreateBallot("CCC333", "Candidate A"),
            CreateBallot("AAA111", "Candidate B"),
            CreateBallot("BBB222", "Candidate A"),
            CreateBallot("DDD444", "Candidate B"),
            CreateBallot("XYZ999", "Candidate B", false),
            CreateBallot("EEE555", "Candidate A")
        };

        // Act
        ElectionResult result =
            ElectionCalculator.CalculateResults(ballots, 10, 10);

        // Assert
        Assert.AreEqual(10, result.EligibleVoterCount);
        Assert.AreEqual(10, result.AuthorizedIdCount);
        Assert.AreEqual(6, result.TotalSubmissions);
        Assert.AreEqual(5, result.ValidatedBallotCount);
        Assert.AreEqual(1, result.FlaggedBallotCount);
        Assert.AreEqual<decimal?>(50m, result.VoterTurnoutPercentage);
        Assert.IsTrue(result.IsProvisional);

        Assert.HasCount(2, result.VoteTotals);

        Assert.AreEqual("Candidate A",
            result.VoteTotals[0].ElectionSelection);
        Assert.AreEqual(3, result.VoteTotals[0].VoteCount);
        Assert.AreEqual(60m, result.VoteTotals[0].Percentage);

        Assert.AreEqual("Candidate B",
            result.VoteTotals[1].ElectionSelection);
        Assert.AreEqual(2, result.VoteTotals[1].VoteCount);
        Assert.AreEqual(40m, result.VoteTotals[1].Percentage);

        CollectionAssert.AreEqual(
            new string[]
            {
                "AAA111", "BBB222", "CCC333", "DDD444", "EEE555"
            },
            result.ValidatedVoterIds.ToArray());
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void CalculateResults_HandlesNoValidBallots(
        bool includeFlaggedBallot)
    {
        // Arrange
        List<BallotValidationResult> ballots =
            new List<BallotValidationResult>();

        if (includeFlaggedBallot)
        {
            ballots.Add(
                CreateBallot("XYZ999", "Candidate A", false));
        }

        // Act
        ElectionResult result =
            ElectionCalculator.CalculateResults(ballots, 10, 10);

        // Assert
        Assert.AreEqual(0, result.ValidatedBallotCount);
        Assert.AreEqual<decimal?>(0m, result.VoterTurnoutPercentage);
        Assert.HasCount(0, result.VoteTotals);
        Assert.HasCount(0, result.ValidatedVoterIds);
        Assert.AreEqual(includeFlaggedBallot, result.IsProvisional);
    }

    [TestMethod]
    public void CalculateResults_HandlesZeroEligibleVoters()
    {
        // Arrange
        BallotValidationResult[] ballots =
            Array.Empty<BallotValidationResult>();

        // Act
        ElectionResult result =
            ElectionCalculator.CalculateResults(ballots, 0, 0);

        // Assert
        Assert.IsNull(result.VoterTurnoutPercentage);
    }

    [TestMethod]
    public void CalculateResults_DoesNotCapTurnout()
    {
        // Arrange
        BallotValidationResult[] ballots =
        {
            CreateBallot("AAA111", "Candidate A"),
            CreateBallot("BBB222", "Candidate B"),
            CreateBallot("CCC333", "Candidate A")
        };

        // Act
        ElectionResult result =
            ElectionCalculator.CalculateResults(ballots, 2, 3);

        // Assert
        Assert.AreEqual<decimal?>(150m, result.VoterTurnoutPercentage);
    }
}