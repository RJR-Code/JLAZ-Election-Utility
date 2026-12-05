using JLAZ.ElectionUtility.Services;
using JLAZ.ElectionUtility.Models;
using System.IO;
using System.Linq;

namespace JLAZ.ElectionUtility.Forms;

public partial class MainForm : Form
{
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
    // Select the official voter ID file
    private void BrowseOfficialIdsButton_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog openFileDialog = new OpenFileDialog();
        openFileDialog.Title = "Select Official Voter ID File";
        openFileDialog.Filter = "CSV files (*.csv)|*.csv";
        openFileDialog.CheckFileExists = true;

        if (openFileDialog.ShowDialog(this) == DialogResult.OK)
        {
            officialIdsFileInput.Text = openFileDialog.FileName;
        }
    }

    // Select the election submissions file
    private void BrowseSubmissionsButton_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog openFileDialog = new OpenFileDialog();
        openFileDialog.Title = "Select Election Submissions File";
        openFileDialog.Filter = "CSV files (*.csv)|*.csv";
        openFileDialog.CheckFileExists = true;

        if (openFileDialog.ShowDialog(this) == DialogResult.OK)
        {
            submissionsFileInput.Text = openFileDialog.FileName;
        }
    }
}