using JLAZ.ElectionUtility.Models;

namespace JLAZ.ElectionUtility.Forms;

partial class MainForm
{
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

    // Initialize the hand-written Windows Forms layout.
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        mainTabControl = new TabControl();
        generateIdsTab = new TabPage("Generate Voter IDs");
        validateVotesTab = new TabPage("Validate Votes");

        InitializeGenerateIdsTab();

        mainTabControl.Dock = DockStyle.Fill;
        mainTabControl.TabPages.AddRange(new[] { generateIdsTab, validateVotesTab });

        InitializeValidateVotesTab();

        Controls.Add(mainTabControl);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1024, 768);
        MinimumSize = new Size(640, 480);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "JLAZ Election Utility";
    }

    private void InitializeGenerateIdsTab()
    {
        generateIdsLayout = CreateTableLayout(2, 1);
        AddPercentColumns(generateIdsLayout, 50, 50);

        InitializeVoterIdSettings();
        InitializeGeneratedIds();

        generateIdsLayout.Controls.Add(voterIdSettingsGroup, 0, 0);
        generateIdsLayout.Controls.Add(generatedIdsGroup, 1, 0);
        generateIdsTab.Controls.Add(generateIdsLayout);
    }

    private void InitializeVoterIdSettings()
    {
        voterIdSettingsGroup = CreateGroupBox("Voter ID Settings");
        voterIdSettingsLayout = CreateTableLayout(2, 12, DockStyle.Top, true, 8);
        AddPercentColumns(voterIdSettingsLayout, 60, 40);

        idCountInput = CreateNumericInput(VoterIdSettings.MinIdCount,
            VoterIdSettings.MaxIdCount, VoterIdSettings.DefaultIdCount, 75);
        idLengthInput = CreateNumericInput(VoterIdSettings.MinIdLength,
            VoterIdSettings.MaxIdLength, VoterIdSettings.DefaultIdLength, 75);

        AddLabeledInput(voterIdSettingsLayout, 0, "Number of IDs:", idCountInput);
        AddLabeledInput(voterIdSettingsLayout, 1, "ID length:", idLengthInput);

        allowedLettersInput = new TextBox
        {
            Text = VoterIdSettings.DefaultAllowedLetters,
            CharacterCasing = CharacterCasing.Upper,
            Dock = DockStyle.Fill
        };
        allowedNumbersInput = new TextBox
        {
            Text = VoterIdSettings.DefaultAllowedNumbers,
            Dock = DockStyle.Fill
        };

        positionalRuleCountInput = CreateDropdown(true);
        positionalRuleCountInput.Items.AddRange(new[] { "None", "One rule", "Two rules" });
        positionalRuleCountInput.SelectedIndex = VoterIdSettings.DefaultPositionalRuleCount;

        AddFullWidth(voterIdSettingsLayout, CreateLabel("Allowed letters:"), 2);
        AddFullWidth(voterIdSettingsLayout, allowedLettersInput, 3);
        AddFullWidth(voterIdSettingsLayout, CreateLabel("Allowed numbers:"), 4);
        AddFullWidth(voterIdSettingsLayout, allowedNumbersInput, 5);
        AddFullWidth(voterIdSettingsLayout, CreateLabel("Positional rules:"), 6);
        AddFullWidth(voterIdSettingsLayout, positionalRuleCountInput, 7);

        rule1Panel = CreateRulePanel(1, idLengthInput.Value,
            VoterIdSettings.DefaultRule1Position, out rule1PositionInput, out rule1CharacterInput);
        rule2Panel = CreateRulePanel(2, idLengthInput.Value,
            VoterIdSettings.DefaultRule2Position, out rule2PositionInput, out rule2CharacterInput);

        AddFullWidth(voterIdSettingsLayout, rule1Panel, 8);
        AddFullWidth(voterIdSettingsLayout, rule2Panel, 9);

        ruleExplanationLabel = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(240, 0),
            Margin = new Padding(3, 10, 3, 3)
        };
        generateIdsButton = CreateActionButton("Generate Voter IDs", true);
        generateIdsButton.Dock = DockStyle.Fill;
        generateIdsButton.Margin = new Padding(3, 10, 3, 3);

        AddFullWidth(voterIdSettingsLayout, ruleExplanationLabel, 10);
        AddFullWidth(voterIdSettingsLayout, generateIdsButton, 11);
        voterIdSettingsGroup.Controls.Add(CreateScrollPanel(voterIdSettingsLayout));
    }

    private void InitializeGeneratedIds()
    {
        generatedIdsGroup = CreateGroupBox("Generated Voter IDs");
        TableLayoutPanel generatedIdsLayout = CreateTableLayout(1, 3, padding: 8);
        generatedIdsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        AddAutoSizeRows(generatedIdsLayout);

        generatedIdsList = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 10),
            HorizontalScrollbar = true,
            IntegralHeight = false
        };
        generatedIdsCountLabel = CreateLabel("0 IDs generated");
        exportIdsButton = CreateActionButton("Export CSV");
        exportIdsButton.Dock = DockStyle.Fill;

        generatedIdsLayout.Controls.Add(generatedIdsList, 0, 0);
        generatedIdsLayout.Controls.Add(generatedIdsCountLabel, 0, 1);
        generatedIdsLayout.Controls.Add(exportIdsButton, 0, 2);
        generatedIdsGroup.Controls.Add(generatedIdsLayout);
    }

    private void InitializeValidateVotesTab()
    {
        validateVotesLayout = CreateTableLayout(1, 2);
        validateVotesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        validateVotesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 60));

        InitializeValidationSettings();
        InitializeElectionResults();

        validateVotesLayout.Controls.Add(voteValidationSettingsGroup, 0, 0);
        validateVotesLayout.Controls.Add(voteValidationResultsGroup, 0, 1);
        validateVotesTab.Controls.Add(validateVotesLayout);
    }

    private void InitializeValidationSettings()
    {
        voteValidationSettingsGroup = CreateGroupBox("Election Validation Settings");
        voteValidationSettingsLayout = CreateTableLayout(2, 7, DockStyle.Top, true, 4);
        voteValidationSettingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        voteValidationSettingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        AddFileSelection(voteValidationSettingsLayout, 0, "Official Voter ID File (CSV):",
            out officialIdsFileInput, out browseOfficialIdsButton);
        AddFileSelection(voteValidationSettingsLayout, 2, "Election Submissions File (CSV):",
            out submissionsFileInput, out browseSubmissionsButton);

        FlowLayoutPanel eligibleVoterCountPanel = CreateFlowPanel();
        eligibleVoterCountInput = CreateNumericInput(1, 10000, 1, 90);
        eligibleVoterCountPanel.Controls.AddRange(new Control[]
        {
            CreateLabel("Eligible voters:"), eligibleVoterCountInput
        });
        AddFullWidth(voteValidationSettingsLayout, eligibleVoterCountPanel, 4);

        TableLayoutPanel columnMappingLayout = CreateTableLayout(2, 2, autoSize: true);
        columnMappingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        columnMappingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        voterIdColumnInput = CreateDropdown(false);
        electionSelectionColumnInput = CreateDropdown(false);
        AddLabeledInput(columnMappingLayout, 0, "Voter ID column:", voterIdColumnInput);
        AddLabeledInput(columnMappingLayout, 1, "Election selection column:", electionSelectionColumnInput);
        AddFullWidth(voteValidationSettingsLayout, columnMappingLayout, 5);

        validateVotesButton = CreateCenteredButton("Validate Votes");
        AddFullWidth(voteValidationSettingsLayout, validateVotesButton, 6);

        // Reduce vertical spacing between validation settings.
        foreach (Control control in voteValidationSettingsLayout.Controls)
        {
            control.Margin = new Padding(3, 1, 3, 1);
        }

        voteValidationSettingsGroup.Controls.Add(CreateScrollPanel(voteValidationSettingsLayout));
    }

    private void InitializeElectionResults()
    {
        voteValidationResultsGroup = CreateGroupBox("Election Results");
        electionResultsLayout = CreateTableLayout(1, 3, padding: 4);
        AddPercentColumns(electionResultsLayout, 100);
        electionResultsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        electionResultsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        electionResultsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        electionResultsTabControl = new TabControl { Dock = DockStyle.Fill };
        voteTotalsTab = new TabPage("Vote Totals");
        flaggedBallotsTab = new TabPage("Flagged Ballots");
        validatedIdsTab = new TabPage("Validated IDs");
        electionResultsTabControl.TabPages.AddRange(new[]
        {
            voteTotalsTab, flaggedBallotsTab, validatedIdsTab
        });
        electionResultsLayout.Controls.Add(electionResultsTabControl, 0, 1);

        TableLayoutPanel electionSummaryLayout = CreateElectionSummary();
        InitializeResultsGrids();
        electionResultsLayout.Controls.Add(electionSummaryLayout, 0, 0);
        electionResultsLayout.Controls.Add(CreateReportExportLayout(), 0, 2);

        Panel electionResultsScrollPanel = CreateScrollPanel(electionResultsLayout);
        electionResultsScrollPanel.AutoScrollMinSize = new Size(0, 320);
        voteValidationResultsGroup.Controls.Add(electionResultsScrollPanel);
    }

    private TableLayoutPanel CreateElectionSummary()
    {
        TableLayoutPanel layout = CreateTableLayout(3, 5, DockStyle.Top, true);
        AddPercentColumns(layout, 33.33F, 33.33F, 33.34F);
        AddAutoSizeRows(layout);

        eligibleVotersResultLabel = new Label();
        authorizedIdsResultLabel = new Label();
        totalSubmissionsResultLabel = new Label();
        validatedBallotsResultLabel = new Label();
        flaggedBallotsResultLabel = new Label();
        voterTurnoutResultLabel = new Label();

        (string Heading, Label Value)[] statistics =
        {
            ("Eligible voters", eligibleVotersResultLabel),
            ("Authorized IDs", authorizedIdsResultLabel),
            ("Submissions", totalSubmissionsResultLabel),
            ("Validated ballots", validatedBallotsResultLabel),
            ("Flagged ballots", flaggedBallotsResultLabel),
            ("Voter turnout", voterTurnoutResultLabel)
        };

        // Preserve the original heading and value order.
        for (int i = 0; i < statistics.Length; i++)
        {
            layout.Controls.Add(new Label { Text = statistics[i].Heading },
                i % layout.ColumnCount, 2 * (i / layout.ColumnCount));
        }
        for (int i = 0; i < statistics.Length; i++)
        {
            layout.Controls.Add(statistics[i].Value,
                i % layout.ColumnCount, 2 * (i / layout.ColumnCount) + 1);
        }

        foreach (Control control in layout.Controls)
        {
            control.AutoSize = true;
            control.Anchor = AnchorStyles.None;
            control.Margin = new Padding(3, 2, 3, 2);

            if (layout.GetRow(control) % 2 == 1)
            {
                control.Text = "—";
                control.Font = new Font(Font.FontFamily, Font.Size * 1.5F, FontStyle.Bold);
            }
        }

        electionResultsStatusLabel = new Label
        {
            Text = "No election validated.",
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = new Padding(4),
            ForeColor = SystemColors.GrayText
        };
        AddFullWidth(layout, electionResultsStatusLabel, 4);
        return layout;
    }

    private void InitializeResultsGrids()
    {
        voteTotalsGrid = CreateResultsGrid(
            ("selection", "Selection", 60),
            ("votes", "Votes", 20),
            ("percentage", "Percentage", 20));
        flaggedBallotsGrid = CreateResultsGrid(
            ("csvRow", "CSV Row", 10),
            ("voterId", "Voter ID", 30),
            ("selection", "Vote Cast", 25),
            ("reason", "Reasons for Flagging", 35));
        flaggedBallotsGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        flaggedBallotsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        validatedIdsGrid = CreateResultsGrid(("voterId", "Validated Voter ID", 100));

        voteTotalsTab.Controls.Add(voteTotalsGrid);
        flaggedBallotsTab.Controls.Add(flaggedBallotsGrid);
        validatedIdsTab.Controls.Add(validatedIdsGrid);
    }

    private TableLayoutPanel CreateReportExportLayout()
    {
        TableLayoutPanel layout = CreateTableLayout(2, 1, DockStyle.Top, true);
        AddPercentColumns(layout, 50, 50);
        AddAutoSizeRows(layout);

        exportAuditButton = CreateCenteredButton("Export Audit CSV");
        exportSummaryButton = CreateCenteredButton("Export Summary TXT");
        layout.Controls.Add(exportAuditButton, 0, 0);
        layout.Controls.Add(exportSummaryButton, 1, 0);

        foreach (Control control in layout.Controls)
        {
            control.Margin = new Padding(4);
        }

        return layout;
    }

    // Shared control factories and layout operations.
    private static TableLayoutPanel CreateTableLayout(int columns, int rows,
        DockStyle dock = DockStyle.Fill, bool autoSize = false, int padding = 0)
    {
        return new TableLayoutPanel
        {
            Dock = dock,
            AutoSize = autoSize,
            Padding = new Padding(padding),
            ColumnCount = columns,
            RowCount = rows
        };
    }

    private static void AddPercentColumns(TableLayoutPanel layout, params float[] widths)
    {
        foreach (float width in widths)
        {
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
        }
    }

    private static void AddAutoSizeRows(TableLayoutPanel layout)
    {
        while (layout.RowStyles.Count < layout.RowCount)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }
    }

    private static void AddFullWidth(TableLayoutPanel layout, Control control, int row)
    {
        layout.Controls.Add(control, 0, row);
        layout.SetColumnSpan(control, layout.ColumnCount);
    }

    private static void AddLabeledInput(TableLayoutPanel layout, int row,
        string text, Control input)
    {
        Label label = CreateLabel(text);
        label.Anchor = AnchorStyles.Left;
        layout.Controls.Add(label, 0, row);
        layout.Controls.Add(input, 1, row);
    }

    private static Label CreateLabel(string text)
    {
        return new Label { Text = text, AutoSize = true };
    }

    private static GroupBox CreateGroupBox(string text)
    {
        return new GroupBox { Text = text, Dock = DockStyle.Fill };
    }

    private static Panel CreateScrollPanel(Control content)
    {
        Panel panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        panel.Controls.Add(content);
        return panel;
    }

    private static FlowLayoutPanel CreateFlowPanel()
    {
        return new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            WrapContents = true
        };
    }

    private static NumericUpDown CreateNumericInput(decimal minimum,
        decimal maximum, decimal value, int width)
    {
        return new NumericUpDown
        {
            Minimum = minimum,
            Maximum = maximum,
            Value = value,
            Width = width
        };
    }

    private static ComboBox CreateDropdown(bool enabled)
    {
        return new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Dock = DockStyle.Fill,
            Enabled = enabled
        };
    }

    private static Button CreateActionButton(string text, bool enabled = false)
    {
        return new Button { Text = text, Height = 35, Enabled = enabled };
    }

    private static Button CreateCenteredButton(string text)
    {
        Button button = CreateActionButton(text);
        button.Anchor = AnchorStyles.None;
        button.Width = 200;
        return button;
    }

    private static void AddFileSelection(TableLayoutPanel layout, int row, string text,
        out TextBox pathInput, out Button browseButton)
    {
        pathInput = new TextBox { ReadOnly = true, Dock = DockStyle.Fill };
        browseButton = new Button { Text = "Browse...", AutoSize = true };
        AddFullWidth(layout, CreateLabel(text), row);
        layout.Controls.Add(pathInput, 0, row + 1);
        layout.Controls.Add(browseButton, 1, row + 1);
    }

    private static FlowLayoutPanel CreateRulePanel(int ruleNumber, decimal maximum,
        decimal defaultPosition, out NumericUpDown positionInput, out TextBox characterInput)
    {
        FlowLayoutPanel panel = CreateFlowPanel();
        positionInput = CreateNumericInput(1, maximum, defaultPosition, 50);
        characterInput = new TextBox
        {
            MaxLength = 1,
            CharacterCasing = CharacterCasing.Upper,
            Width = 35
        };
        panel.Controls.AddRange(new Control[]
        {
            CreateLabel($"Rule {ruleNumber}: Position"), positionInput,
            CreateLabel("is"), characterInput
        });
        return panel;
    }

    private static DataGridView CreateResultsGrid(
        params (string Name, string Heading, float Weight)[] columns)
    {
        DataGridView grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            BackgroundColor = SystemColors.Window
        };

        foreach (var column in columns)
        {
            grid.Columns.Add(column.Name, column.Heading);
        }
        foreach (var column in columns)
        {
            grid.Columns[column.Name]!.FillWeight = column.Weight;
        }

        return grid;
    }
}
