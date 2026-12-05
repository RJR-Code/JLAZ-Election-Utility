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
        idCountInput.Minimum = 1;
        idCountInput.Maximum = 10000;
        idCountInput.Value = 60;
        idCountInput.Width = 75;

        Label idLengthLabel = new Label();
        idLengthLabel.Text = "ID length:";
        idLengthLabel.AutoSize = true;
        idLengthLabel.Anchor = AnchorStyles.Left;

        // ID length input control
        idLengthInput = new NumericUpDown();
        idLengthInput.Minimum = 3;
        idLengthInput.Maximum = 64;
        idLengthInput.Value = 16;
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
        allowedLettersInput.Text = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        allowedLettersInput.CharacterCasing = CharacterCasing.Upper;
        allowedLettersInput.Dock = DockStyle.Fill;


        Label allowedNumbersLabel = new Label();
        allowedNumbersLabel.Text = "Allowed numbers:";
        allowedNumbersLabel.AutoSize = true;

        // Allowed numbers input control
        allowedNumbersInput = new TextBox();
        allowedNumbersInput.Text = "0123456789";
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
        positionalRuleCountInput.SelectedIndex = 0;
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
        rule1PositionInput.Value = 1;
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
        rule2PositionInput.Value = 2;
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

    #endregion
}
