using JLAZ.ElectionUtility.Models;

namespace JLAZ.ElectionUtility.Forms;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;
    private TabControl mainTabControl;
    private TabPage generateIdsTab;
    private TabPage validateVotesTab;
    private TableLayoutPanel validateVotesLayout;
    private GroupBox voteValidationSettingsGroup;
    private GroupBox voteValidationResultsGroup;
    private TableLayoutPanel voteValidationSettingsLayout;
    private TextBox officialIdsFileInput;
    private Button browseOfficialIdsButton;
    private TextBox submissionsFileInput;
    private Button browseSubmissionsButton;
    private NumericUpDown eligibleVoterCountInput;
    private ComboBox voterIdColumnInput;
    private ComboBox electionSelectionColumnInput;
    private Button validateVotesButton;
    private TableLayoutPanel electionResultsLayout;
    private TabControl electionResultsTabControl;
    private TabPage voteTotalsTab;
    private TabPage flaggedBallotsTab;
    private TabPage validatedIdsTab;
    private Label eligibleVotersResultLabel;
    private Label authorizedIdsResultLabel;
    private Label totalSubmissionsResultLabel;
    private Label validatedBallotsResultLabel;
    private Label flaggedBallotsResultLabel;
    private Label voterTurnoutResultLabel;
    private Label electionResultsStatusLabel;
    private DataGridView voteTotalsGrid;
    private DataGridView flaggedBallotsGrid;
    private DataGridView validatedIdsGrid;
    private Button exportAuditButton;
    private Button exportSummaryButton;
    private TableLayoutPanel generateIdsLayout;
    private GroupBox voterIdSettingsGroup;
    private GroupBox generatedIdsGroup;
    private TableLayoutPanel voterIdSettingsLayout;
    private NumericUpDown idCountInput;
    private NumericUpDown idLengthInput;
    private TextBox allowedLettersInput;
    private TextBox allowedNumbersInput;
    private ComboBox positionalRuleCountInput;
    private FlowLayoutPanel rule1Panel;
    private FlowLayoutPanel rule2Panel;
    private NumericUpDown rule1PositionInput;
    private NumericUpDown rule2PositionInput;
    private TextBox rule1CharacterInput;
    private TextBox rule2CharacterInput;
    private Label ruleExplanationLabel;
    private Button generateIdsButton;
    private ListBox generatedIdsList;
    private Label generatedIdsCountLabel;
    private Button exportIdsButton;


    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        mainTabControl = new TabControl();
        generateIdsTab = new TabPage();
        validateVotesTab = new TabPage();
        generateIdsTab.Text = "Generate Voter IDs";
        validateVotesTab.Text = "Validate Votes";
        generateIdsLayout = new TableLayoutPanel();
        voterIdSettingsGroup = new GroupBox();
        generatedIdsGroup = new GroupBox();

        generateIdsLayout.Dock = DockStyle.Fill;
        generateIdsLayout.ColumnCount = 2;
        generateIdsLayout.RowCount = 1;
        generateIdsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        generateIdsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        voterIdSettingsGroup.Text = "Voter ID Settings";
        voterIdSettingsGroup.Dock = DockStyle.Fill;

        voterIdSettingsLayout = new TableLayoutPanel();
        voterIdSettingsLayout.Dock = DockStyle.Top;
        voterIdSettingsLayout.AutoSize = true;
        voterIdSettingsLayout.Padding = new Padding(8);
        voterIdSettingsLayout.ColumnCount = 2;
        // Number of rows in the layout. Marking this because it has changed some over time.
        voterIdSettingsLayout.RowCount = 12;
        voterIdSettingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        voterIdSettingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

        Label idCountLabel = new Label();
        idCountLabel.Text = "Number of IDs:";
        idCountLabel.AutoSize = true;
        idCountLabel.Anchor = AnchorStyles.Left;

        // Number of IDs input control
        idCountInput = new NumericUpDown();
        idCountInput.Minimum = VoterIdSettings.MinIdCount;
        idCountInput.Maximum = VoterIdSettings.MaxIdCount;
        idCountInput.Value = VoterIdSettings.DefaultIdCount;
        idCountInput.Width = 75;

        Label idLengthLabel = new Label();
        idLengthLabel.Text = "ID length:";
        idLengthLabel.AutoSize = true;
        idLengthLabel.Anchor = AnchorStyles.Left;

        // ID length input control
        idLengthInput = new NumericUpDown();
        idLengthInput.Minimum = VoterIdSettings.MinIdLength;
        idLengthInput.Maximum = VoterIdSettings.MaxIdLength;
        idLengthInput.Value = VoterIdSettings.DefaultIdLength;
        idLengthInput.Width = 75;

        voterIdSettingsLayout.Controls.Add(idCountLabel, 0, 0);
        voterIdSettingsLayout.Controls.Add(idCountInput, 1, 0);
        voterIdSettingsLayout.Controls.Add(idLengthLabel, 0, 1);
        voterIdSettingsLayout.Controls.Add(idLengthInput, 1, 1);

        Label allowedLettersLabel = new Label();
        allowedLettersLabel.Text = "Allowed letters:";
        allowedLettersLabel.AutoSize = true;

        // Allowed letters input control
        allowedLettersInput = new TextBox();
        allowedLettersInput.Text = VoterIdSettings.DefaultAllowedLetters;
        allowedLettersInput.CharacterCasing = CharacterCasing.Upper;
        allowedLettersInput.Dock = DockStyle.Fill;


        Label allowedNumbersLabel = new Label();
        allowedNumbersLabel.Text = "Allowed numbers:";
        allowedNumbersLabel.AutoSize = true;

        // Allowed numbers input control
        allowedNumbersInput = new TextBox();
        allowedNumbersInput.Text = VoterIdSettings.DefaultAllowedNumbers;
        allowedNumbersInput.Dock = DockStyle.Fill;

        voterIdSettingsLayout.Controls.Add(allowedLettersLabel, 0, 2);
        voterIdSettingsLayout.SetColumnSpan(allowedLettersLabel, 2);

        voterIdSettingsLayout.Controls.Add(allowedLettersInput, 0, 3);
        voterIdSettingsLayout.SetColumnSpan(allowedLettersInput, 2);

        voterIdSettingsLayout.Controls.Add(allowedNumbersLabel, 0, 4);
        voterIdSettingsLayout.SetColumnSpan(allowedNumbersLabel, 2);

        voterIdSettingsLayout.Controls.Add(allowedNumbersInput, 0, 5);
        voterIdSettingsLayout.SetColumnSpan(allowedNumbersInput, 2);

        // Positional rules
        Label positionalRulesLabel = new Label();
        positionalRulesLabel.Text = "Positional rules:";
        positionalRulesLabel.AutoSize = true;

        // Positional rules dropdown
        positionalRuleCountInput = new ComboBox();
        positionalRuleCountInput.DropDownStyle = ComboBoxStyle.DropDownList;
        positionalRuleCountInput.Items.AddRange(
            new string[] { "None", "One rule", "Two rules" });
        positionalRuleCountInput.SelectedIndex = VoterIdSettings.DefaultPositionalRuleCount;
        positionalRuleCountInput.Dock = DockStyle.Fill;


        voterIdSettingsLayout.Controls.Add(positionalRulesLabel, 0, 6);
        voterIdSettingsLayout.SetColumnSpan(positionalRulesLabel, 2);

        voterIdSettingsLayout.Controls.Add(positionalRuleCountInput, 0, 7);
        voterIdSettingsLayout.SetColumnSpan(positionalRuleCountInput, 2);

        // Rule 1 layout
        rule1Panel = new FlowLayoutPanel();
        rule1Panel.AutoSize = true;
        rule1Panel.Dock = DockStyle.Fill;
        rule1Panel.WrapContents = true;

        // Rule 1 position input
        rule1PositionInput = new NumericUpDown();
        rule1PositionInput.Minimum = 1;
        rule1PositionInput.Maximum = idLengthInput.Value;
        rule1PositionInput.Value = VoterIdSettings.DefaultRule1Position;
        rule1PositionInput.Width = 50;

        // Rule 1 character
        rule1CharacterInput = new TextBox();
        rule1CharacterInput.MaxLength = 1;
        rule1CharacterInput.CharacterCasing = CharacterCasing.Upper;
        rule1CharacterInput.Width = 35;

        rule1Panel.Controls.Add(new Label()
        {
            Text = "Rule 1: Position",
            AutoSize = true
        });
        rule1Panel.Controls.Add(rule1PositionInput);
        rule1Panel.Controls.Add(new Label()
        {
            Text = "is",
            AutoSize = true
        });
        rule1Panel.Controls.Add(rule1CharacterInput);

        // Rule 2 layout
        rule2Panel = new FlowLayoutPanel();
        rule2Panel.AutoSize = true;
        rule2Panel.Dock = DockStyle.Fill;
        rule2Panel.WrapContents = true;

        // Rule 2 position input
        rule2PositionInput = new NumericUpDown();
        rule2PositionInput.Minimum = 1;
        rule2PositionInput.Maximum = idLengthInput.Value;
        rule2PositionInput.Value = VoterIdSettings.DefaultRule2Position;
        rule2PositionInput.Width = 50;

        // Rule 2 character input
        rule2CharacterInput = new TextBox();
        rule2CharacterInput.MaxLength = 1;
        rule2CharacterInput.CharacterCasing = CharacterCasing.Upper;
        rule2CharacterInput.Width = 35;

        rule2Panel.Controls.Add(new Label()
        {
            Text = "Rule 2: Position",
            AutoSize = true
        });
        rule2Panel.Controls.Add(rule2PositionInput);
        rule2Panel.Controls.Add(new Label()
        {
            Text = "is",
            AutoSize = true
        });
        rule2Panel.Controls.Add(rule2CharacterInput);

        // Add both rule panels to the settings layout
        voterIdSettingsLayout.Controls.Add(rule1Panel, 0, 8);
        voterIdSettingsLayout.SetColumnSpan(rule1Panel, 2);

        voterIdSettingsLayout.Controls.Add(rule2Panel, 0, 9);
        voterIdSettingsLayout.SetColumnSpan(rule2Panel, 2);

        // Plain-English explanation of positional rules
        ruleExplanationLabel = new Label();
        ruleExplanationLabel.AutoSize = true;
        ruleExplanationLabel.MaximumSize = new Size(240, 0);
        ruleExplanationLabel.Margin = new Padding(3, 10, 3, 3);

        voterIdSettingsLayout.Controls.Add(ruleExplanationLabel, 0, 10);
        voterIdSettingsLayout.SetColumnSpan(ruleExplanationLabel, 2);

        // Generate voter IDs button
        generateIdsButton = new Button();
        generateIdsButton.Text = "Generate Voter IDs";
        generateIdsButton.Dock = DockStyle.Fill;
        generateIdsButton.Height = 35;
        generateIdsButton.Margin = new Padding(3, 10, 3, 3);

        voterIdSettingsLayout.Controls.Add(generateIdsButton, 0, 11);
        voterIdSettingsLayout.SetColumnSpan(generateIdsButton, 2);

        voterIdSettingsGroup.Controls.Add(voterIdSettingsLayout);

        // Scrollable container for voter ID settings
        Panel voterIdScrollPanel = new Panel();
        voterIdScrollPanel.Dock = DockStyle.Fill;
        voterIdScrollPanel.AutoScroll = true;

        // Add the settings layout to the scrollable panel
        voterIdScrollPanel.Controls.Add(voterIdSettingsLayout);
        voterIdSettingsGroup.Controls.Add(voterIdScrollPanel);

        generatedIdsGroup.Text = "Generated Voter IDs";
        generatedIdsGroup.Dock = DockStyle.Fill;

        // Layout for generated voter IDs
        TableLayoutPanel generatedIdsLayout = new TableLayoutPanel();
        generatedIdsLayout.Dock = DockStyle.Fill;
        generatedIdsLayout.Padding = new Padding(8);
        generatedIdsLayout.ColumnCount = 1;
        generatedIdsLayout.RowCount = 3;

        generatedIdsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        generatedIdsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        generatedIdsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // Generated voter ID list
        generatedIdsList = new ListBox();
        generatedIdsList.Dock = DockStyle.Fill;
        generatedIdsList.Font = new Font("Consolas", 10);
        generatedIdsList.HorizontalScrollbar = true;
        generatedIdsList.IntegralHeight = false;

        // Generated ID count
        generatedIdsCountLabel = new Label();
        generatedIdsCountLabel.Text = "0 IDs generated";
        generatedIdsCountLabel.AutoSize = true;

        // Export CSV button
        exportIdsButton = new Button();
        exportIdsButton.Text = "Export CSV";
        exportIdsButton.Dock = DockStyle.Fill;
        exportIdsButton.Height = 35;
        exportIdsButton.Enabled = false;

        // Add controls to the results layout
        generatedIdsLayout.Controls.Add(generatedIdsList, 0, 0);
        generatedIdsLayout.Controls.Add(generatedIdsCountLabel, 0, 1);
        generatedIdsLayout.Controls.Add(exportIdsButton, 0, 2);

        generatedIdsGroup.Controls.Add(generatedIdsLayout);

        generateIdsLayout.Controls.Add(voterIdSettingsGroup, 0, 0);
        generateIdsLayout.Controls.Add(generatedIdsGroup, 1, 0);

        generateIdsTab.Controls.Add(generateIdsLayout);

        mainTabControl.Dock = DockStyle.Fill;
        mainTabControl.TabPages.Add(generateIdsTab);
        mainTabControl.TabPages.Add(validateVotesTab);

        // Main layout for the vote validation tab
        validateVotesLayout = new TableLayoutPanel();
        validateVotesLayout.Dock = DockStyle.Fill;
        validateVotesLayout.ColumnCount = 1;
        validateVotesLayout.RowCount = 2;

        validateVotesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        validateVotesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 60));

        // Election validation settings
        voteValidationSettingsGroup = new GroupBox();
        voteValidationSettingsGroup.Text = "Election Validation Settings";
        voteValidationSettingsGroup.Dock = DockStyle.Fill;

        // Layout for election validation settings
        voteValidationSettingsLayout = new TableLayoutPanel();
        voteValidationSettingsLayout.Dock = DockStyle.Top;
        voteValidationSettingsLayout.AutoSize = true;
        voteValidationSettingsLayout.Padding = new Padding(4);
        voteValidationSettingsLayout.ColumnCount = 2;
        //Noting that the rowcount is here, because I fiddled with the rows a lot on my other layout.
        voteValidationSettingsLayout.RowCount = 7;

        voteValidationSettingsLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));
        voteValidationSettingsLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.AutoSize));

        // Official voter ID file label
        Label officialIdsFileLabel = new Label();
        officialIdsFileLabel.Text = "Official Voter ID File (CSV):";
        officialIdsFileLabel.AutoSize = true;

        // Selected file path
        officialIdsFileInput = new TextBox();
        officialIdsFileInput.ReadOnly = true;
        officialIdsFileInput.Dock = DockStyle.Fill;

        // Browse button
        browseOfficialIdsButton = new Button();
        browseOfficialIdsButton.Text = "Browse...";
        browseOfficialIdsButton.AutoSize = true;

        // Add controls to the settings layout
        voteValidationSettingsLayout.Controls.Add(officialIdsFileLabel, 0, 0);
        voteValidationSettingsLayout.SetColumnSpan(officialIdsFileLabel, 2);

        voteValidationSettingsLayout.Controls.Add(officialIdsFileInput, 0, 1);
        voteValidationSettingsLayout.Controls.Add(browseOfficialIdsButton, 1, 1);

        // Election submissions file label
        Label submissionsFileLabel = new Label();
        submissionsFileLabel.Text = "Election Submissions File (CSV):";
        submissionsFileLabel.AutoSize = true;

        // Selected submissions file path
        submissionsFileInput = new TextBox();
        submissionsFileInput.ReadOnly = true;
        submissionsFileInput.Dock = DockStyle.Fill;

        // Browse submissions button
        browseSubmissionsButton = new Button();
        browseSubmissionsButton.Text = "Browse...";
        browseSubmissionsButton.AutoSize = true;

        // Add submissions controls to the settings layout
        voteValidationSettingsLayout.Controls.Add(submissionsFileLabel, 0, 2);
        voteValidationSettingsLayout.SetColumnSpan(submissionsFileLabel, 2);

        voteValidationSettingsLayout.Controls.Add(submissionsFileInput, 0, 3);
        voteValidationSettingsLayout.Controls.Add(browseSubmissionsButton, 1, 3);

        // Eligible voter count layout
        FlowLayoutPanel eligibleVoterCountPanel = new FlowLayoutPanel();
        eligibleVoterCountPanel.AutoSize = true;
        eligibleVoterCountPanel.Dock = DockStyle.Fill;

        // Eligible voter count label
        Label eligibleVoterCountLabel = new Label();
        eligibleVoterCountLabel.Text = "Eligible voters:";
        eligibleVoterCountLabel.AutoSize = true;

        // Eligible voter count input
        eligibleVoterCountInput = new NumericUpDown();
        eligibleVoterCountInput.Minimum = 1;
        eligibleVoterCountInput.Maximum = 10000;
        eligibleVoterCountInput.Value = 1;
        eligibleVoterCountInput.Width = 90;

        // Add controls to the panel
        eligibleVoterCountPanel.Controls.Add(eligibleVoterCountLabel);
        eligibleVoterCountPanel.Controls.Add(eligibleVoterCountInput);

        // Add the panel to the settings layout
        voteValidationSettingsLayout.Controls.Add(eligibleVoterCountPanel, 0, 4);
        voteValidationSettingsLayout.SetColumnSpan(eligibleVoterCountPanel, 2);

        // Column mapping layout
        TableLayoutPanel columnMappingLayout = new TableLayoutPanel();
        columnMappingLayout.Dock = DockStyle.Fill;
        columnMappingLayout.AutoSize = true;
        columnMappingLayout.ColumnCount = 2;
        columnMappingLayout.RowCount = 2;

        columnMappingLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.AutoSize));
        columnMappingLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        // Voter ID column selection
        Label voterIdColumnLabel = new Label();
        voterIdColumnLabel.Text = "Voter ID column:";
        voterIdColumnLabel.AutoSize = true;
        voterIdColumnLabel.Anchor = AnchorStyles.Left;

        voterIdColumnInput = new ComboBox();
        voterIdColumnInput.DropDownStyle = ComboBoxStyle.DropDownList;
        voterIdColumnInput.Dock = DockStyle.Fill;
        voterIdColumnInput.Enabled = false;

        // Election selection column
        Label electionSelectionColumnLabel = new Label();
        electionSelectionColumnLabel.Text = "Election selection column:";
        electionSelectionColumnLabel.AutoSize = true;
        electionSelectionColumnLabel.Anchor = AnchorStyles.Left;

        electionSelectionColumnInput = new ComboBox();
        electionSelectionColumnInput.DropDownStyle = ComboBoxStyle.DropDownList;
        electionSelectionColumnInput.Dock = DockStyle.Fill;
        electionSelectionColumnInput.Enabled = false;

        // Add controls to the column mapping layout
        columnMappingLayout.Controls.Add(voterIdColumnLabel, 0, 0);
        columnMappingLayout.Controls.Add(voterIdColumnInput, 1, 0);

        columnMappingLayout.Controls.Add(electionSelectionColumnLabel, 0, 1);
        columnMappingLayout.Controls.Add(electionSelectionColumnInput, 1, 1);

        // Add column mapping to the settings layout
        voteValidationSettingsLayout.Controls.Add(columnMappingLayout, 0, 5);
        voteValidationSettingsLayout.SetColumnSpan(columnMappingLayout, 2);

        // Validate votes button
        validateVotesButton = new Button();
        validateVotesButton.Text = "Validate Votes";
        validateVotesButton.Anchor = AnchorStyles.None;
        validateVotesButton.Width = 200;
        validateVotesButton.Height = 35;
        validateVotesButton.Enabled = false;

        // Add validation button to the settings layout
        voteValidationSettingsLayout.Controls.Add(validateVotesButton, 0, 6);
        voteValidationSettingsLayout.SetColumnSpan(validateVotesButton, 2);

        voteValidationSettingsGroup.Controls.Add(voteValidationSettingsLayout);

        // Scrollable container for vote validation settings
        Panel voteValidationScrollPanel = new Panel();
        voteValidationScrollPanel.Dock = DockStyle.Fill;
        voteValidationScrollPanel.AutoScroll = true;

        // Reduce vertical spacing between validation settings
        foreach (Control control in voteValidationSettingsLayout.Controls)
        {
            control.Margin = new Padding(3, 1, 3, 1);
        }

        // Add the settings layout to the scrollable panel
        voteValidationScrollPanel.Controls.Add(voteValidationSettingsLayout);
        voteValidationSettingsGroup.Controls.Add(voteValidationScrollPanel);

        // Election results
        voteValidationResultsGroup = new GroupBox();
        voteValidationResultsGroup.Text = "Election Results";
        voteValidationResultsGroup.Dock = DockStyle.Fill;

        // Main election results layout
        electionResultsLayout = new TableLayoutPanel();
        electionResultsLayout.Dock = DockStyle.Fill;
        electionResultsLayout.Padding = new Padding(4);
        electionResultsLayout.ColumnCount = 1;
        electionResultsLayout.RowCount = 3;

        electionResultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        electionResultsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        electionResultsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        electionResultsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // Election results tabs
        electionResultsTabControl = new TabControl();
        electionResultsTabControl.Dock = DockStyle.Fill;

        voteTotalsTab = new TabPage("Vote Totals");
        flaggedBallotsTab = new TabPage("Flagged Ballots");
        validatedIdsTab = new TabPage("Validated IDs");

        // Add tabs to the results tab control
        electionResultsTabControl.TabPages.Add(voteTotalsTab);
        electionResultsTabControl.TabPages.Add(flaggedBallotsTab);
        electionResultsTabControl.TabPages.Add(validatedIdsTab);

        // Add the results tab control to the middle row
        electionResultsLayout.Controls.Add(electionResultsTabControl, 0, 1);

        // Election summary statistics layout
        TableLayoutPanel electionSummaryLayout = new TableLayoutPanel();
        electionSummaryLayout.Dock = DockStyle.Top;
        electionSummaryLayout.AutoSize = true;
        electionSummaryLayout.ColumnCount = 3;
        electionSummaryLayout.RowCount = 5;

        electionSummaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        electionSummaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        electionSummaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));

        // Automatically size all summary layout rows
        for (int i = 0; i < electionSummaryLayout.RowCount; i++)
        {
            electionSummaryLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        // Summary statistic headings
        electionSummaryLayout.Controls.Add(new Label { Text = "Eligible voters" }, 0, 0);
        electionSummaryLayout.Controls.Add(new Label { Text = "Authorized IDs" }, 1, 0);
        electionSummaryLayout.Controls.Add(new Label { Text = "Submissions" }, 2, 0);

        electionSummaryLayout.Controls.Add(new Label { Text = "Validated ballots" }, 0, 2);
        electionSummaryLayout.Controls.Add(new Label { Text = "Flagged ballots" }, 1, 2);
        electionSummaryLayout.Controls.Add(new Label { Text = "Voter turnout" }, 2, 2);

        // Summary statistic values
        eligibleVotersResultLabel = new Label();
        authorizedIdsResultLabel = new Label();
        totalSubmissionsResultLabel = new Label();
        validatedBallotsResultLabel = new Label();
        flaggedBallotsResultLabel = new Label();
        voterTurnoutResultLabel = new Label();

        // Add statistic values beneath their headings
        electionSummaryLayout.Controls.Add(eligibleVotersResultLabel, 0, 1);
        electionSummaryLayout.Controls.Add(authorizedIdsResultLabel, 1, 1);
        electionSummaryLayout.Controls.Add(totalSubmissionsResultLabel, 2, 1);

        electionSummaryLayout.Controls.Add(validatedBallotsResultLabel, 0, 3);
        electionSummaryLayout.Controls.Add(flaggedBallotsResultLabel, 1, 3);
        electionSummaryLayout.Controls.Add(voterTurnoutResultLabel, 2, 3);

        // Apply consistent summary formatting
        foreach (Control control in electionSummaryLayout.Controls)
        {
            control.AutoSize = true;
            control.Anchor = AnchorStyles.None;
            control.Margin = new Padding(3, 2, 3, 2);

            // Odd-numbered rows contain statistic values
            if (electionSummaryLayout.GetRow(control) % 2 == 1)
            {
                control.Text = "—";
                control.Font = new Font(Font.FontFamily, Font.Size * 1.5F, FontStyle.Bold);
            }
        }

        // Election results status
        electionResultsStatusLabel = new Label();
        electionResultsStatusLabel.Text = "No election validated.";
        electionResultsStatusLabel.AutoSize = true;
        electionResultsStatusLabel.Anchor = AnchorStyles.None;
        electionResultsStatusLabel.Margin = new Padding(4);
        electionResultsStatusLabel.ForeColor = SystemColors.GrayText;

        // Add status label across all three columns
        electionSummaryLayout.Controls.Add(electionResultsStatusLabel, 0, 4);
        electionSummaryLayout.SetColumnSpan(electionResultsStatusLabel, 3);

        // Create election results grids
        voteTotalsGrid = CreateResultsGrid();
        flaggedBallotsGrid = CreateResultsGrid();
        validatedIdsGrid = CreateResultsGrid();

        // Define vote totals columns
        voteTotalsGrid.Columns.Add("selection", "Selection");
        voteTotalsGrid.Columns.Add("votes", "Votes");
        voteTotalsGrid.Columns.Add("percentage", "Percentage");

        voteTotalsGrid.Columns["selection"]!.FillWeight = 60;
        voteTotalsGrid.Columns["votes"]!.FillWeight = 20;
        voteTotalsGrid.Columns["percentage"]!.FillWeight = 20;

        // Define flagged ballot columns
        flaggedBallotsGrid.Columns.Add("csvRow", "CSV Row");
        flaggedBallotsGrid.Columns.Add("voterId", "Voter ID");
        flaggedBallotsGrid.Columns.Add("selection", "Vote Cast");
        flaggedBallotsGrid.Columns.Add("reason", "Reasons for Flagging");

        flaggedBallotsGrid.Columns["csvRow"]!.FillWeight = 10;
        flaggedBallotsGrid.Columns["voterId"]!.FillWeight = 30;
        flaggedBallotsGrid.Columns["selection"]!.FillWeight = 25;
        flaggedBallotsGrid.Columns["reason"]!.FillWeight = 35;

        // Allow lengthy ballot details to remain fully visible
        flaggedBallotsGrid.DefaultCellStyle.WrapMode =
            DataGridViewTriState.True;

        flaggedBallotsGrid.AutoSizeRowsMode =
            DataGridViewAutoSizeRowsMode.AllCells;

        // Define validated voter ID column
        validatedIdsGrid.Columns.Add("voterId", "Validated Voter ID");

        // Add grids to their respective tabs
        voteTotalsTab.Controls.Add(voteTotalsGrid);
        flaggedBallotsTab.Controls.Add(flaggedBallotsGrid);
        validatedIdsTab.Controls.Add(validatedIdsGrid);

        // Add summary statistics to the results layout
        electionResultsLayout.Controls.Add(electionSummaryLayout, 0, 0);

        // Report export layout
        TableLayoutPanel reportExportLayout = new TableLayoutPanel();
        reportExportLayout.Dock = DockStyle.Top;
        reportExportLayout.AutoSize = true;
        reportExportLayout.ColumnCount = 2;
        reportExportLayout.RowCount = 1;

        reportExportLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        reportExportLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        reportExportLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // Report export buttons
        exportAuditButton = new Button();
        exportAuditButton.Text = "Export Audit CSV";

        exportSummaryButton = new Button();
        exportSummaryButton.Text = "Export Summary TXT";

        // Add buttons to export layout
        reportExportLayout.Controls.Add(exportAuditButton, 0, 0);
        reportExportLayout.Controls.Add(exportSummaryButton, 1, 0);

        // Apply consistent button configuration
        foreach (Control control in reportExportLayout.Controls)
        {
            control.Anchor = AnchorStyles.None;
            control.Width = 200;
            control.Height = 35;
            control.Enabled = false;
            control.Margin = new Padding(4);
        }

        // Add report export layout beneath results tabs
        electionResultsLayout.Controls.Add(reportExportLayout, 0, 2);

        // Scrollable container for election results
        Panel electionResultsScrollPanel = new Panel();
        electionResultsScrollPanel.Dock = DockStyle.Fill;
        electionResultsScrollPanel.AutoScroll = true;
        electionResultsScrollPanel.AutoScrollMinSize = new Size(0, 320);

        // Add the results layout to the scrollable panel
        electionResultsScrollPanel.Controls.Add(electionResultsLayout);
        voteValidationResultsGroup.Controls.Add(electionResultsScrollPanel);

        // Add both groups to the validation layout
        validateVotesLayout.Controls.Add(voteValidationSettingsGroup, 0, 0);
        validateVotesLayout.Controls.Add(voteValidationResultsGroup, 0, 1);

        validateVotesTab.Controls.Add(validateVotesLayout);


        Controls.Add(mainTabControl);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1024, 768);
        MinimumSize = new Size(640, 480);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "JLAZ Election Utility";
    }

    // Create a read-only election results grid
    private DataGridView CreateResultsGrid()
    {
        DataGridView grid = new DataGridView();

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.RowHeadersVisible = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.BackgroundColor = SystemColors.Window;

        return grid;
    }

    #endregion
}
