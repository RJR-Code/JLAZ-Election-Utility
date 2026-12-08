using JLAZ.ElectionUtility.Models;
using JLAZ.ElectionUtility.Services;

namespace JLAZ.ElectionUtility.Tests;

[TestClass]
public class FileExporterTests
{
    private static void WithExportPath(Action<string> test)
    {
        string filePath = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}.tmp");

        try
        {
            test(filePath);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    private static ElectionResult CreateElectionResult()
    {
        BallotValidationResult validBallot =
            new BallotValidationResult
            {
                Ballot = new BallotSubmission
                {
                    SourceRowNumber = 2,
                    VoterId = "ABC123",
                    ElectionSelection = "Candidate \"A\", Jr."
                }
            };

        BallotValidationResult flaggedBallot =
            new BallotValidationResult
            {
                Ballot = new BallotSubmission
                {
                    SourceRowNumber = 3,
                    VoterId = "XYZ999",
                    ElectionSelection = "Candidate B"
                }
            };

        flaggedBallot.FlaggingReasons.Add(
            "Unauthorized voter ID");

        return ElectionCalculator.CalculateResults(
            new[] { validBallot, flaggedBallot }, 2, 2);
    }

    [TestMethod]
    public void ExportCsv_WritesHeaderAndVoterIds()
    {
        string[] voterIds = { "ABC123", "DEF456" };

        WithExportPath(filePath =>
        {
            // Act
            VoterIdExporter.ExportCsv(filePath, voterIds);

            // Assert
            CollectionAssert.AreEqual(
                new string[] { "code", "ABC123", "DEF456" },
                File.ReadAllLines(filePath));
        });
    }

    [TestMethod]
    public void ExportAuditCsv_PreservesBallotDetails()
    {
        // Arrange
        ElectionResult result = CreateElectionResult();

        WithExportPath(filePath =>
        {
            // Act
            ElectionReportExporter.ExportAuditCsv(
                filePath, result);

            // Assert
            CollectionAssert.AreEqual(
                new string[]
                {
                "CSV Row,Voter ID,Selection,Status,Reasons",
                "2,\"ABC123\",\"Candidate \"\"A\"\", Jr.\",\"Validated\",\"\"",
                "3,\"XYZ999\",\"Candidate B\",\"Flagged\",\"Unauthorized voter ID\""
                },
                File.ReadAllLines(filePath));
        });
    }

    [TestMethod]
    public void ExportSummaryTxt_PreservesMembershipPrivacy()
    {
        // Arrange
        ElectionResult result = CreateElectionResult();

        WithExportPath(filePath =>
        {
            // Act
            ElectionReportExporter.ExportSummaryTxt(
                filePath, result);

            // Assert
            CollectionAssert.AreEqual(
                new string[]
                {
                "JLAZ ELECTION RESULTS",
                new string('=', 40),
                "",
                "Eligible voters: 2",
                "Authorized IDs: 2",
                "Total submissions: 2",
                "Validated ballots: 1",
                "Flagged ballots: 1",
                $"Voter turnout: {50m:N2}%",
                "",
                "STATUS: PROVISIONAL - Flagged ballots require review.",
                "",
                "VOTE TOTALS",
                new string('-', 40),
                $"Candidate \"A\", Jr.: 1 ({100m:N2}%)",
                "",
                "VALIDATED VOTER IDS",
                new string('-', 40),
                "ABC123"
                },
                File.ReadAllLines(filePath));
        });
    }

    [TestMethod]
    [DataRow("ids", "code")]
    [DataRow("audit", "CSV Row,Voter ID,Selection,Status,Reasons")]
    [DataRow("summary", "JLAZ ELECTION RESULTS")]
    public void Export_RespectsOverwritePermission(
    string exportType,
    string expectedHeader)
    {
        // Arrange
        ElectionResult result = CreateElectionResult();

        Action<string, bool> export = exportType switch
        {
            "ids" => (path, overwrite) =>
                VoterIdExporter.ExportCsv(
                    path, new[] { "ABC123" }, overwrite),

            "audit" => (path, overwrite) =>
                ElectionReportExporter.ExportAuditCsv(
                    path, result, overwrite),

            "summary" => (path, overwrite) =>
                ElectionReportExporter.ExportSummaryTxt(
                    path, result, overwrite),

            _ => throw new ArgumentException("Unknown export type.")
        };

        WithExportPath(filePath =>
        {
            File.WriteAllText(filePath, "Original file contents");

            // Verify unauthorized overwriting is rejected
            Assert.ThrowsExactly<IOException>(
                () => export(filePath, false));

            Assert.AreEqual(
                "Original file contents",
                File.ReadAllText(filePath));

            // Verify authorized overwriting succeeds
            export(filePath, true);

            Assert.AreEqual(
                expectedHeader,
                File.ReadAllLines(filePath)[0]);
        });
    }
}