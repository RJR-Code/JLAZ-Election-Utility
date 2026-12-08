using JLAZ.ElectionUtility.Models;
using JLAZ.ElectionUtility.Services;

namespace JLAZ.ElectionUtility.Tests;

[TestClass]
public class CsvImporterTests
{
    private static void WithCsvFile(
        string contents,
        Action<string> test)
    {
        string filePath = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}.csv");

        try
        {
            File.WriteAllText(filePath, contents);
            test(filePath);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [TestMethod]
    public void ReadRecords_HandlesQuotedFieldsAndBlankRows()
    {
        // Arrange
        string contents =
            "code,selection\r\n" +
            "ABC123,\"Candidate A, Jr.\"\r\n" +
            ",\r\n" +
            "DEF456,\"Candidate \"\"B\"\"\"\r\n";

        WithCsvFile(contents, filePath =>
        {
            // Act
            List<CsvRecord> records =
                CsvImporter.ReadRecords(
                    filePath, out string[] headers);

            // Assert
            CollectionAssert.AreEqual(
                new string[] { "code", "selection" },
                headers);

            Assert.HasCount(2, records);

            Assert.AreEqual("ABC123", records[0].Fields[0]);
            Assert.AreEqual("Candidate A, Jr.", records[0].Fields[1]);

            Assert.AreEqual("DEF456", records[1].Fields[0]);
            Assert.AreEqual("Candidate \"B\"", records[1].Fields[1]);
        });
    }

    [TestMethod]
    public void ReadRecords_HandlesHeaderOnlyFile()
    {
        // Arrange
        string contents = "code,selection\r\n";

        WithCsvFile(contents, filePath =>
        {
            // Act
            List<CsvRecord> records =
                CsvImporter.ReadRecords(
                    filePath, out string[] headers);

            // Assert
            Assert.HasCount(2, headers);
            Assert.HasCount(0, records);
        });
    }

    [TestMethod]
    [DataRow("code,code",
        "The CSV file contains duplicate column names.")]
    [DataRow("code,",
        "The CSV file contains unnamed columns.")]
    public void ReadHeaders_RejectsInvalidHeaders(
        string header,
        string expectedError)
    {
        // Arrange
        string contents = header + "\r\nABC123,DEF456\r\n";

        WithCsvFile(contents, filePath =>
        {
            // Act and Assert
            InvalidDataException exception =
                Assert.ThrowsExactly<InvalidDataException>(
                    () => CsvImporter.ReadHeaders(filePath));

            Assert.AreEqual(expectedError, exception.Message);
        });
    }
}