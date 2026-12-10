using JLAZ.ElectionUtility.Models;
using JLAZ.ElectionUtility.Services;

namespace JLAZ.ElectionUtility.Tests;

[TestClass]
public class ElectionProcessorTests
{
    private static void WithElectionFiles(
        Action<string, string> test)
    {
        string directory = Path.Combine(
            Path.GetTempPath(), Guid.NewGuid().ToString());

        Directory.CreateDirectory(directory);

        try
        {
            string officialPath = Path.Combine(directory, "official.csv");
            string submissionsPath = Path.Combine(directory, "submissions.csv");

            File.WriteAllText(officialPath,
                "code\r\nABC123\r\nDEF456\r\nGHI789\r\n");

            File.WriteAllText(submissionsPath,
                "code,selection\r\n" +
                "ABC123,Candidate A\r\n" +
                "DEF456,Candidate B\r\n" +
                "XYZ999,Candidate A\r\n");

            test(officialPath, submissionsPath);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [TestMethod]
    public void ProcessElection_ReturnsCorrectResults()
    {
        WithElectionFiles((officialPath, submissionsPath) =>
        {
            // Act
            ElectionResult result = ElectionProcessor.ProcessElection(
                officialPath,
                submissionsPath,
                new[] { "code", "selection" },
                0, 1, 4);

            // Assert
            Assert.AreEqual(4, result.EligibleVoterCount);
            Assert.AreEqual(3, result.AuthorizedIdCount);
            Assert.AreEqual(3, result.TotalSubmissions);
            Assert.AreEqual(2, result.ValidatedBallotCount);
            Assert.AreEqual(1, result.FlaggedBallotCount);
            Assert.AreEqual<decimal?>(50m, result.VoterTurnoutPercentage);
            Assert.IsTrue(result.IsProvisional);
            Assert.HasCount(2, result.VoteTotals);

            Assert.IsTrue(result.VoteTotals.All(total =>
                total.VoteCount == 1 && total.Percentage == 50m));

            CollectionAssert.AreEqual(
                new[] { "ABC123", "DEF456" },
                result.ValidatedVoterIds.ToArray());
        });
    }

    [TestMethod]
    public void ProcessElection_RejectsChangedHeaders()
    {
        WithElectionFiles((officialPath, submissionsPath) =>
        {
            // Act and Assert
            InvalidDataException exception =
                Assert.ThrowsExactly<InvalidDataException>(() =>
                    ElectionProcessor.ProcessElection(
                        officialPath,
                        submissionsPath,
                        new[] { "code", "candidate" },
                        0, 1, 4));

            Assert.Contains(
                "The election submission column headers have changed.",
                exception.Message);
        });
    }
}