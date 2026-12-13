using JLAZ.ElectionUtility.Models;
using JLAZ.ElectionUtility.Services;

namespace JLAZ.ElectionUtility.Tests;

[TestClass]
public class MutationRegressionTests
{
    [TestMethod]
    [DataRow(1, 16)]
    [DataRow(10000, 16)]
    [DataRow(60, 64)]
    public void ValidateSettings_AcceptsInclusiveLimits(int count, int length)
    {
        VoterIdSettings settings = new VoterIdSettings
        {
            IdCount = count,
            IdLength = length
        };

        Assert.HasCount(0, VoterIdSettingsValidator.ValidateSettings(settings));
    }

    [TestMethod]
    [DataRow(1, 4, true)]
    [DataRow(1, 5, false)]
    [DataRow(2, 6, true)]
    [DataRow(2, 7, false)]
    public void ValidateSettings_EnforcesPositionalCapacity(
        int ruleCount, int count, bool expectedValid)
    {
        VoterIdSettings settings = new VoterIdSettings
        {
            IdCount = count,
            IdLength = 3,
            AllowedLetters = "A",
            AllowedNumbers = "1",
            PositionalRuleCount = ruleCount,
            Rule1Position = 3,
            Rule1Character = 'A',
            Rule2Position = 1,
            Rule2Character = '1'
        };

        List<string> errors = VoterIdSettingsValidator.ValidateSettings(settings);
        if (expectedValid)
        {
            Assert.HasCount(0, errors);
        }
        else
        {
            int capacity = ruleCount == 1 ? 4 : 6;
            Assert.HasCount(1, errors);
            Assert.AreEqual($"The current settings allow only {capacity:N0} unique IDs.",
                errors[0]);
        }
    }

    [TestMethod]
    public void GenerateIds_RejectsInvalidSettings()
    {
        VoterIdSettings settings = new VoterIdSettings { IdCount = 0 };

        Assert.ThrowsExactly<ArgumentException>(() => VoterIdGenerator.GenerateIds(settings));
    }

    [TestMethod]
    [DataRow(-1, 1)]
    [DataRow(0, -1)]
    [DataRow(0, 0)]
    public void ProcessSubmissions_RejectsInvalidColumnAssignments(int id, int selection)
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
            BallotValidator.ProcessSubmissions(Array.Empty<CsvRecord>(), id, selection));
    }

    [TestMethod]
    [DataRow(2, 1)]
    [DataRow(0, 2)]
    public void ProcessSubmissions_RejectsMissingAssignedColumns(int id, int selection)
    {
        CsvRecord[] records =
        {
            new CsvRecord { SourceRowNumber = 2, Fields = new[] { "ABC123", "Candidate A" } }
        };

        Assert.ThrowsExactly<InvalidDataException>(() =>
            BallotValidator.ProcessSubmissions(records, id, selection));
    }

    [TestMethod]
    public void ProcessSubmissions_AcceptsReversedColumnAssignments()
    {
        CsvRecord[] records =
        {
            new CsvRecord { SourceRowNumber = 2, Fields = new[] { "Candidate A", "ABC123" } }
        };

        List<BallotSubmission> submissions = BallotValidator.ProcessSubmissions(records, 1, 0);

        Assert.HasCount(1, submissions);
        Assert.AreEqual("ABC123", submissions[0].VoterId);
        Assert.AreEqual("Candidate A", submissions[0].ElectionSelection);
    }

    [TestMethod]
    public void ReadRecords_PreservesPartiallyBlankRows()
    {
        WithTemporaryDirectory(directory =>
        {
            string path = Path.Combine(directory, "submissions.csv");
            File.WriteAllText(path, "code,selection\r\n,Candidate A\r\nABC123,\r\n,\r\n");

            List<CsvRecord> records = CsvImporter.ReadRecords(path);

            Assert.HasCount(2, records);
            CollectionAssert.AreEqual(new[] { "", "Candidate A" }, records[0].Fields);
            CollectionAssert.AreEqual(new[] { "ABC123", "" }, records[1].Fields);
        });
    }

    [TestMethod]
    public void FindDuplicateSubmissionIds_IgnoresMissingIds()
    {
        BallotSubmission[] submissions =
        {
            new BallotSubmission { VoterId = "" },
            new BallotSubmission { VoterId = "   " }
        };

        Assert.HasCount(0, BallotValidator.FindDuplicateSubmissionIds(submissions));
    }

    [TestMethod]
    public void ProcessElection_RejectsMultipleOfficialHeadersWithoutRecords()
    {
        WithTemporaryDirectory(directory =>
        {
            string official = Path.Combine(directory, "official.csv");
            string submissions = Path.Combine(directory, "submissions.csv");
            File.WriteAllText(official, "code,extra\r\n");
            File.WriteAllText(submissions, "code,selection\r\n");

            InvalidDataException error = Assert.ThrowsExactly<InvalidDataException>(() =>
                ElectionProcessor.ProcessElection(official, submissions,
                    new[] { "code", "selection" }, 0, 1, 1));

            Assert.AreEqual("The official voter ID file must contain exactly one column.",
                error.Message);
        });
    }

    [TestMethod]
    public void ExportSummaryTxt_ReportsUnavailableTurnoutAndEmptyResults()
    {
        WithTemporaryDirectory(directory =>
        {
            string path = Path.Combine(directory, "summary.txt");
            ElectionReportExporter.ExportSummaryTxt(path, new ElectionResult());

            string[] lines = File.ReadAllLines(path);
            CollectionAssert.Contains(lines, "Voter turnout: Not available");
            CollectionAssert.Contains(lines, "STATUS: Validation complete - No flagged ballots.");
            CollectionAssert.Contains(lines, "No validated votes.");
            CollectionAssert.Contains(lines, "No validated voter IDs.");
        });
    }

    [TestMethod]
    public void ExportAuditCsv_PreservesMultipleFlaggingReasons()
    {
        WithTemporaryDirectory(directory =>
        {
            string path = Path.Combine(directory, "audit.csv");
            BallotValidationResult ballot = new BallotValidationResult
            {
                Ballot = new BallotSubmission { SourceRowNumber = 2, VoterId = "XYZ999" }
            };
            ballot.FlaggingReasons.Add("Unauthorized voter ID");
            ballot.FlaggingReasons.Add("Missing election selection");
            ElectionResult result = new ElectionResult { Ballots = new[] { ballot } };

            ElectionReportExporter.ExportAuditCsv(path, result);

            Assert.AreEqual(
                "2,\"XYZ999\",\"\",\"Flagged\",\"Unauthorized voter ID; Missing election selection\"",
                File.ReadAllLines(path)[1]);
        });
    }

    private static void WithTemporaryDirectory(Action<string> test)
    {
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(directory);

        try
        {
            test(directory);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }
}
