using JLAZ.ElectionUtility.Services;
using JLAZ.ElectionUtility.Models;
using System.IO;
using System.Linq;

namespace JLAZ.ElectionUtility.Forms;

public partial class MainForm : Form
{
    private ElectionResult? currentElectionResult;

    public MainForm()
    {
        InitializeComponent();

        // Connect input change events
        positionalRuleCountInput.SelectedIndexChanged += UpdateRuleVisibility;
        idLengthInput.ValueChanged += UpdateRulePositionLimits;
        generateIdsButton.Click += GenerateIdsButton_Click;
        exportIdsButton.Click += ExportIdsButton_Click;

        browseOfficialIdsButton.Click += BrowseOfficialIdsButton_Click;
        browseSubmissionsButton.Click += BrowseSubmissionsButton_Click;

        voterIdColumnInput.SelectedIndexChanged += ColumnSelectionChanged;
        electionSelectionColumnInput.SelectedIndexChanged += ColumnSelectionChanged;

        validateVotesButton.Click += ValidateVotesButton_Click;
        exportAuditButton.Click += ExportAuditButton_Click;
        exportSummaryButton.Click += ExportSummaryButton_Click;
        eligibleVoterCountInput.ValueChanged += EligibleVoterCountChanged;

        // Update the explanation when rule inputs change
        positionalRuleCountInput.SelectedIndexChanged += UpdateRuleExplanation;
        rule1PositionInput.ValueChanged += UpdateRuleExplanation;
        rule2PositionInput.ValueChanged += UpdateRuleExplanation;
        rule1CharacterInput.TextChanged += UpdateRuleExplanation;
        rule2CharacterInput.TextChanged += UpdateRuleExplanation;

        // Apply initial rule visibility
        UpdateRuleVisibility(this, EventArgs.Empty);
        UpdateRuleExplanation(this, EventArgs.Empty);
    }

    // Explain the selected positional rules
    private void UpdateRuleExplanation(object? sender, EventArgs e)
    {
        int ruleCount = positionalRuleCountInput.SelectedIndex;

        if (ruleCount == 0)
        {
            ruleExplanationLabel.Text =
                "No positional rules are required.";
        }
        else if (string.IsNullOrEmpty(rule1CharacterInput.Text) ||
            (ruleCount == 2 && string.IsNullOrEmpty(rule2CharacterInput.Text)))
        {
            ruleExplanationLabel.Text =
                "Enter a character for each selected rule.";
        }
        else if (ruleCount == 1)
        {
            ruleExplanationLabel.Text =
                $"The character at position {rule1PositionInput.Value} " +
                $"must be {rule1CharacterInput.Text}.";
        }
        else
        {
            ruleExplanationLabel.Text =
                $"The character at position {rule1PositionInput.Value} " +
                $"must be {rule1CharacterInput.Text}, or position " +
                $"{rule2PositionInput.Value} must be " +
                $"{rule2CharacterInput.Text}, or both.";
        }
    }

    // Show or hide positional rule inputs
    private void UpdateRuleVisibility(object? sender, EventArgs e)
    {
        rule1Panel.Visible = positionalRuleCountInput.SelectedIndex >= 1;
        rule2Panel.Visible = positionalRuleCountInput.SelectedIndex == 2;
    }

    // Keep rule positions within the ID length
    private void UpdateRulePositionLimits(object? sender, EventArgs e)
    {
        rule1PositionInput.Maximum = idLengthInput.Value;
        rule2PositionInput.Maximum = idLengthInput.Value;
    }

    // Generate voter IDs using the current interface settings
    private void GenerateIdsButton_Click(object? sender, EventArgs e)
    {
        // Collect settings from the interface
        VoterIdSettings settings = new VoterIdSettings()
        {
            IdCount = (int)idCountInput.Value,
            IdLength = (int)idLengthInput.Value,
            AllowedLetters = allowedLettersInput.Text,
            AllowedNumbers = allowedNumbersInput.Text,

            PositionalRuleCount = positionalRuleCountInput.SelectedIndex,

            Rule1Position = (int)rule1PositionInput.Value,
            Rule1Character = rule1CharacterInput.Text.Length == 1
                ? rule1CharacterInput.Text[0] : null,

            Rule2Position = (int)rule2PositionInput.Value,
            Rule2Character = rule2CharacterInput.Text.Length == 1
                ? rule2CharacterInput.Text[0] : null
        };

        try
        {
            // Generate voter IDs
            List<string> generatedIds = VoterIdGenerator.GenerateIds(settings);

            // Clear previous results
            generatedIdsList.Items.Clear();

            // Display the generated IDs
            foreach (string voterId in generatedIds)
            {
                generatedIdsList.Items.Add(voterId);
            }

            generatedIdsCountLabel.Text =
                $"{generatedIds.Count:N0} IDs generated";

            // Enable exporting after successful generation
            exportIdsButton.Enabled = true;
        }
        catch (ArgumentException ex)
        {
            // Display configuration validation errors
            MessageBox.Show(
                this,
                ex.Message,
                "Invalid Settings",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // Export the currently displayed voter IDs
    private void ExportIdsButton_Click(object? sender, EventArgs e)
    {
        List<string> voterIds = generatedIdsList.Items.Cast<string>().ToList();

        // Configure the Save As dialog
        using SaveFileDialog saveFileDialog = new SaveFileDialog();
        saveFileDialog.Title = "Export Voter IDs";
        saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
        saveFileDialog.FileName = "voter_ids.csv";
        saveFileDialog.DefaultExt = "csv";
        saveFileDialog.AddExtension = true;
        saveFileDialog.OverwritePrompt = false;

        // Stop if the user cancels
        if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        // Check whether the selected file already exists
        bool overwriteExisting = File.Exists(saveFileDialog.FileName);

        // Require confirmation before overwriting
        if (overwriteExisting)
        {
            DialogResult confirmation = MessageBox.Show(
                this,
                "This file already exists. Do you want to replace it?",
                "Confirm Overwrite",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }
        }

        try
        {
            // Export the voter IDs
            VoterIdExporter.ExportCsv(
                saveFileDialog.FileName,
                voterIds,
                overwriteExisting);

            MessageBox.Show(
                this,
                "Voter IDs exported successfully.",
                "Export Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (IOException ex)
        {
            MessageBox.Show(
                this,
                ex.Message,
                "File Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (UnauthorizedAccessException ex)
        {
            MessageBox.Show(
                this,
                ex.Message,
                "Access Denied",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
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
            // Import and verify official voter ID records
            List<CsvRecord> officialRecords = CsvImporter.ReadRecords(
                officialIdsFileInput.Text, out string[] officialHeaders);

            if (officialHeaders.Length != 1)
            {
                throw new InvalidDataException(
                    "The official voter ID file must contain exactly one column.");
            }

            OfficialVoterIdResult officialIds =
                BallotValidator.ProcessOfficialIds(officialRecords);

            // Import election submission records
            List<CsvRecord> submissionRecords = CsvImporter.ReadRecords(
                submissionsFileInput.Text, out string[] submissionHeaders);

            // Verify column headers have not changed since assignment
            if (!voterIdColumnInput.Items.Cast<string>()
                .SequenceEqual(submissionHeaders, StringComparer.Ordinal))
            {
                throw new InvalidDataException(
                    "The election submission column headers have changed. " +
                    "Please select the file again and reassign the columns.");
            }

            // Convert CSV records into ballot submissions
            List<BallotSubmission> submissions =
                BallotValidator.ProcessSubmissions(
                    submissionRecords,
                    voterIdColumnInput.SelectedIndex,
                    electionSelectionColumnInput.SelectedIndex);

            // Validate submitted ballots
            List<BallotValidationResult> results =
                BallotValidator.ValidateBallots(submissions, officialIds);

            // Calculate and display election results
            currentElectionResult = ElectionCalculator.CalculateResults(
                results,
                (int)eligibleVoterCountInput.Value,
                officialIds.AuthorizedIds.Count);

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
                this,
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
            electionResultsStatusLabel.ForeColor = Color.DarkOrange;
        }
        else
        {
            electionResultsStatusLabel.Text =
                "Validation complete — no flagged ballots.";
            electionResultsStatusLabel.ForeColor = Color.DarkGreen;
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

    // Handle report file selection, overwrite protection, and export
    private void ExportElectionReport(
        string title,
        string filter,
        string fileName,
        string extension,
        Action<string, ElectionResult, bool> exportMethod)
    {
        if (currentElectionResult == null)
        {
            return;
        }

        // Configure the Save As dialog
        using SaveFileDialog dialog = new SaveFileDialog();

        dialog.Title = title;
        dialog.Filter = filter;
        dialog.FileName = fileName;
        dialog.DefaultExt = extension;
        dialog.AddExtension = true;
        dialog.OverwritePrompt = false;

        // Stop if the user cancels
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            // Protect original election input files
            string exportPath = Path.GetFullPath(dialog.FileName);

            if (string.Equals(
                    exportPath,
                    Path.GetFullPath(officialIdsFileInput.Text),
                    StringComparison.OrdinalIgnoreCase) ||
                string.Equals(
                    exportPath,
                    Path.GetFullPath(submissionsFileInput.Text),
                    StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    this,
                    "An original election input file cannot be overwritten.",
                    "Protected Election File",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Require confirmation before overwriting an existing file
            bool overwriteExisting = File.Exists(exportPath);

            if (overwriteExisting)
            {
                DialogResult confirmation = MessageBox.Show(
                    this,
                    "This file already exists. Do you want to replace it?",
                    "Confirm Overwrite",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (confirmation != DialogResult.Yes)
                {
                    return;
                }
            }

            // Export the selected report
            exportMethod(
                exportPath,
                currentElectionResult,
                overwriteExisting);

            MessageBox.Show(
                this,
                "Election report exported successfully.",
                "Export Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is ArgumentException ||
            ex is NotSupportedException)
        {
            MessageBox.Show(
                this,
                ex.Message,
                "Export Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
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
        electionResultsStatusLabel.ForeColor = SystemColors.GrayText;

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
        using OpenFileDialog dialog = new OpenFileDialog();

        dialog.Title = "Select Official Voter ID File";
        dialog.Filter = "CSV files (*.csv)|*.csv";
        dialog.CheckFileExists = true;

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            // Read and validate the CSV headers
            string[] headers = CsvImporter.ReadHeaders(dialog.FileName);

            // Require a single voter ID column
            if (headers.Length != 1)
            {
                throw new InvalidDataException(
                    "The official voter ID file must contain exactly one column.");
            }

            // Read the official voter ID records
            List<CsvRecord> records = CsvImporter.ReadRecords(dialog.FileName);

            // Require at least one voter ID
            if (records.Count == 0)
            {
                throw new InvalidDataException(
                    "The official voter ID file contains no voter IDs.");
            }

            // Update the interface
            officialIdsFileInput.Text = dialog.FileName;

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
                this,
                ex.Message,
                "CSV Import Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // Select the election submissions file
    private void BrowseSubmissionsButton_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog dialog = new OpenFileDialog();

        dialog.Title = "Select Election Submissions File";
        dialog.Filter = "CSV files (*.csv)|*.csv";
        dialog.CheckFileExists = true;

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            // Read and validate the CSV headers
            string[] headers = CsvImporter.ReadHeaders(dialog.FileName);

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
            submissionsFileInput.Text = dialog.FileName;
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
                this,
                ex.Message,
                "CSV Import Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}