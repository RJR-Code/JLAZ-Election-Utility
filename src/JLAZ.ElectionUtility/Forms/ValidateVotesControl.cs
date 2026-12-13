using JLAZ.ElectionUtility.Services;
using JLAZ.ElectionUtility.Models;
using System.IO;
using System.Linq;

namespace JLAZ.ElectionUtility.Forms;

public partial class ValidateVotesControl : UserControl
{
    private ElectionResult? currentElectionResult;

    public ValidateVotesControl()
    {
        InitializeComponent();

        browseOfficialIdsButton.Click += BrowseOfficialIdsButton_Click;
        browseSubmissionsButton.Click += BrowseSubmissionsButton_Click;

        voterIdColumnInput.SelectedIndexChanged += ColumnSelectionChanged;
        electionSelectionColumnInput.SelectedIndexChanged += ColumnSelectionChanged;

        validateVotesButton.Click += ValidateVotesButton_Click;
        exportAuditButton.Click += ExportAuditButton_Click;
        exportSummaryButton.Click += ExportSummaryButton_Click;
        eligibleVoterCountInput.ValueChanged += EligibleVoterCountChanged;
    }

    // Update validation readiness when column assignments change
    private void ColumnSelectionChanged(object? sender, EventArgs e)
    {
        ClearElectionResults();
        UpdateValidationReadiness();
    }

    // Execute the ballot validation workflow
    private void ValidateVotesButton_Click(object? sender, EventArgs e)
    {
        ClearElectionResults();

        try
        {
            currentElectionResult = ElectionProcessor.ProcessElection(
                officialIdsFileInput.Text,
                submissionsFileInput.Text,
                voterIdColumnInput.Items.Cast<string>(),
                voterIdColumnInput.SelectedIndex,
                electionSelectionColumnInput.SelectedIndex,
                (int)eligibleVoterCountInput.Value);

            DisplaySummaryStatistics(currentElectionResult);
            DisplayVoteTotals(currentElectionResult);
            DisplayFlaggedBallots(currentElectionResult);
            DisplayValidatedIds(currentElectionResult);

            // Enable report exports after successful validation
            exportAuditButton.Enabled = true;
            exportSummaryButton.Enabled = true;
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is InvalidDataException ||
            ex is CsvHelper.CsvFormatException ||
            ex is ArgumentException)
        {
            MessageBox.Show(
                FindForm(),
                ex.Message,
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // Display calculated election summary statistics
    private void DisplaySummaryStatistics(ElectionResult result)
    {
        eligibleVotersResultLabel.Text =
            result.EligibleVoterCount.ToString("N0");

        authorizedIdsResultLabel.Text =
            result.AuthorizedIdCount.ToString("N0");

        totalSubmissionsResultLabel.Text =
            result.TotalSubmissions.ToString("N0");

        validatedBallotsResultLabel.Text =
            result.ValidatedBallotCount.ToString("N0");

        flaggedBallotsResultLabel.Text =
            result.FlaggedBallotCount.ToString("N0");

        voterTurnoutResultLabel.Text =
            result.VoterTurnoutPercentage.HasValue
                ? $"{result.VoterTurnoutPercentage.Value:N2}%"
                : "—";

        // Indicate whether the results require administrative review
        if (result.IsProvisional)
        {
            electionResultsStatusLabel.Text =
                "Provisional results — flagged ballots require review.";
            electionResultsStatusLabel.ForeColor = ControlFactory.WarningText;
            flaggedBallotsResultLabel.ForeColor = ControlFactory.WarningText;
        }
        else
        {
            electionResultsStatusLabel.Text =
                "Validation complete — no flagged ballots.";
            electionResultsStatusLabel.ForeColor = ControlFactory.SuccessText;
            flaggedBallotsResultLabel.ForeColor = ControlFactory.TextColor;
        }
    }

    // Display calculated vote totals and percentages
    private void DisplayVoteTotals(ElectionResult result)
    {
        voteTotalsGrid.Rows.Clear();

        foreach (VoteTotal total in result.VoteTotals)
        {
            voteTotalsGrid.Rows.Add(
                total.ElectionSelection,
                total.VoteCount.ToString("N0"),
                $"{total.Percentage:N2}%");
        }
    }

    // Display flagged ballots and all applicable reasons
    private void DisplayFlaggedBallots(ElectionResult result)
    {
        flaggedBallotsGrid.Rows.Clear();

        foreach (BallotValidationResult ballot in result.Ballots)
        {
            if (!ballot.IsValid)
            {
                flaggedBallotsGrid.Rows.Add(
                    ballot.Ballot.SourceRowNumber,
                    ballot.Ballot.VoterId,
                    ballot.Ballot.ElectionSelection,
                    string.Join("; ", ballot.FlaggingReasons));
            }
        }
    }

    // Display alphabetized validated voter IDs
    private void DisplayValidatedIds(ElectionResult result)
    {
        validatedIdsGrid.Rows.Clear();

        foreach (string voterId in result.ValidatedVoterIds)
        {
            validatedIdsGrid.Rows.Add(voterId);
        }
    }

    // Export the administrative election audit
    private void ExportAuditButton_Click(object? sender, EventArgs e)
    {
        ExportElectionReport(
            "Export Administrative Audit",
            "CSV files (*.csv)|*.csv",
            "election_audit.csv",
            "csv",
            ElectionReportExporter.ExportAuditCsv);
    }

    // Export the membership-facing election summary
    private void ExportSummaryButton_Click(object? sender, EventArgs e)
    {
        ExportElectionReport(
            "Export Membership Summary",
            "Text files (*.txt)|*.txt",
            "election_summary.txt",
            "txt",
            ElectionReportExporter.ExportSummaryTxt);
    }

    // Export the selected election report
    private void ExportElectionReport(
        string title,
        string filter,
        string fileName,
        string extension,
        Action<string, ElectionResult, bool> exportMethod)
    {
        ElectionResult? result = currentElectionResult;

        if (result == null)
        {
            return;
        }

        FileDialogHelper.ExportFile(
            this,
            title,
            filter,
            fileName,
            extension,
            "Election report exported successfully.",
            (path, overwrite) => exportMethod(path, result, overwrite),
            officialIdsFileInput.Text,
            submissionsFileInput.Text);
    }

    // Clear results when the eligible voter count changes
    private void EligibleVoterCountChanged(object? sender, EventArgs e)
    {
        ClearElectionResults();
    }

    // Clear previous election results and disable report exports
    private void ClearElectionResults()
    {
        currentElectionResult = null;
        eligibleVotersResultLabel.Text = "—";
        authorizedIdsResultLabel.Text = "—";
        totalSubmissionsResultLabel.Text = "—";
        validatedBallotsResultLabel.Text = "—";
        flaggedBallotsResultLabel.Text = "—";
        voterTurnoutResultLabel.Text = "—";

        voteTotalsGrid.Rows.Clear();
        flaggedBallotsGrid.Rows.Clear();
        validatedIdsGrid.Rows.Clear();

        electionResultsStatusLabel.Text = "No election validated.";
        electionResultsStatusLabel.ForeColor = ControlFactory.MutedText;
        flaggedBallotsResultLabel.ForeColor = ControlFactory.TextColor;

        exportAuditButton.Enabled = false;
        exportSummaryButton.Enabled = false;
    }

    // Determine whether the election is ready for validation
    private void UpdateValidationReadiness()
    {
        validateVotesButton.Enabled =
            !string.IsNullOrWhiteSpace(officialIdsFileInput.Text) &&
            !string.IsNullOrWhiteSpace(submissionsFileInput.Text) &&
            voterIdColumnInput.SelectedIndex >= 0 &&
            electionSelectionColumnInput.SelectedIndex >= 0 &&
            voterIdColumnInput.SelectedIndex != electionSelectionColumnInput.SelectedIndex;
    }

    // Select the official voter ID file
    private void BrowseOfficialIdsButton_Click(object? sender, EventArgs e)
    {
        string? filePath = FileDialogHelper.SelectCsvFile(this, "Select Official Voter ID File");

        if (filePath == null)
        {
            return;
        }

        try
        {
            // Read official voter ID records and headers
            List<CsvRecord> records =
                CsvImporter.ReadRecords(filePath, out string[] headers);

            // Require a single voter ID column
            if (headers.Length != 1)
            {
                throw new InvalidDataException(
                    "The official voter ID file must contain exactly one column.");
            }

            // Require at least one voter ID
            if (records.Count == 0)
            {
                throw new InvalidDataException(
                    "The official voter ID file contains no voter IDs.");
            }

            // Update the interface
            officialIdsFileInput.Text = filePath;

            ClearElectionResults();
            UpdateValidationReadiness();
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is InvalidDataException ||
            ex is CsvHelper.CsvFormatException)
        {
            MessageBox.Show(
                FindForm(),
                ex.Message,
                "CSV Import Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // Select the election submissions file
    private void BrowseSubmissionsButton_Click(object? sender, EventArgs e)
    {
        string? filePath = FileDialogHelper.SelectCsvFile(this, "Select Election Submissions File");

        if (filePath == null)
        {
            return;
        }

        try
        {
            // Read and validate the CSV headers
            string[] headers = CsvImporter.ReadHeaders(filePath);

            // Require enough columns for both assignments
            if (headers.Length < 2)
            {
                throw new InvalidDataException(
                    "The submissions file must contain at least two columns.");
            }

            // Clear previous column assignments
            voterIdColumnInput.Items.Clear();
            electionSelectionColumnInput.Items.Clear();

            // Populate both column dropdowns
            voterIdColumnInput.Items.AddRange(headers);
            electionSelectionColumnInput.Items.AddRange(headers);

            // Update the interface
            submissionsFileInput.Text = filePath;
            voterIdColumnInput.Enabled = true;
            electionSelectionColumnInput.Enabled = true;

            ClearElectionResults();
            UpdateValidationReadiness();
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is InvalidDataException ||
            ex is CsvHelper.CsvFormatException)
        {
            MessageBox.Show(
                FindForm(),
                ex.Message,
                "CSV Import Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
