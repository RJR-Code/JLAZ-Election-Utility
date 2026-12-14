using JLAZ.ElectionUtility.Models;
using static JLAZ.ElectionUtility.Forms.ControlFactory;

namespace JLAZ.ElectionUtility.Forms;

partial class ValidateVotesControl
{
    private TableLayoutPanel validateVotesLayout = null!;
    private GroupBox voteValidationSettingsGroup = null!;
    private GroupBox voteValidationResultsGroup = null!;
    private TableLayoutPanel voteValidationSettingsLayout = null!;
    private TextBox officialIdsFileInput = null!;
    private Button browseOfficialIdsButton = null!;
    private TextBox submissionsFileInput = null!;
    private Button browseSubmissionsButton = null!;
    private NumericUpDown eligibleVoterCountInput = null!;
    private ComboBox voterIdColumnInput = null!;
    private ComboBox electionSelectionColumnInput = null!;
    private Button validateVotesButton = null!;
    private TableLayoutPanel electionResultsLayout = null!;
    private TabControl electionResultsTabControl = null!;
    private TabPage voteTotalsTab = null!;
    private TabPage flaggedBallotsTab = null!;
    private TabPage validatedIdsTab = null!;
    private Label eligibleVotersResultLabel = null!;
    private Label authorizedIdsResultLabel = null!;
    private Label totalSubmissionsResultLabel = null!;
    private Label validatedBallotsResultLabel = null!;
    private Label flaggedBallotsResultLabel = null!;
    private Label voterTurnoutResultLabel = null!;
    private Label electionResultsStatusLabel = null!;
    private DataGridView voteTotalsGrid = null!;
    private DataGridView flaggedBallotsGrid = null!;
    private DataGridView validatedIdsGrid = null!;
    private Button exportAuditButton = null!;
    private Button exportSummaryButton = null!;

    private void InitializeComponent()
    {
        AutoScaleMode = AutoScaleMode.Inherit;
        Dock = DockStyle.Fill;
        TabStop = false;

        validateVotesLayout = CreateTableLayout(1, 2);
        AddPercentColumns(validateVotesLayout, 100);
        validateVotesLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        validateVotesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        InitializeValidationSettings();
        InitializeElectionResults();

        validateVotesLayout.Controls.Add(voteValidationSettingsGroup, 0, 0);
        validateVotesLayout.Controls.Add(voteValidationResultsGroup, 0, 1);
        validateVotesLayout.MinimumSize = new Size(900, 850);
        Panel validateVotesScrollPanel = CreateScrollPanel(validateVotesLayout);
        validateVotesScrollPanel.AutoScrollMinSize = validateVotesLayout.MinimumSize;
        Controls.Add(validateVotesScrollPanel);
    }

    private void InitializeValidationSettings()
    {
        voteValidationSettingsGroup = CreateGroupBox("Election Validation Settings");
        voteValidationSettingsGroup.AutoSize = true;
        voteValidationSettingsGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        voteValidationSettingsLayout = CreateTableLayout(2, 7, DockStyle.Top, true, 4);
        voteValidationSettingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        voteValidationSettingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        AddAutoSizeRows(voteValidationSettingsLayout);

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
        AddAutoSizeRows(columnMappingLayout);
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

        // The settings row follows its preferred height instead of clipping at 40%.
        voteValidationSettingsGroup.Controls.Add(voteValidationSettingsLayout);
    }

    private void InitializeElectionResults()
    {
        voteValidationResultsGroup = CreateGroupBox("Election Results");
        electionResultsLayout = CreateTableLayout(1, 3, padding: 4);
        AddPercentColumns(electionResultsLayout, 100);
        electionResultsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        electionResultsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        electionResultsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        electionResultsTabControl = new TabControl
        {
            Dock = DockStyle.Fill,
            Padding = new Point(9, 3)
        };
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
        layout.BackColor = SummarySurface;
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
            layout.Controls.Add(CreateLabel(statistics[i].Heading),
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
                control.ForeColor = TextColor;
                control.Font = new Font(Font.FontFamily, Font.Size * 1.4F,
                    control == flaggedBallotsResultLabel ? FontStyle.Regular : FontStyle.Bold);
            }
            else
            {
                control.ForeColor = MutedText;
            }
        }

        electionResultsStatusLabel = new Label
        {
            Text = "No election validated.",
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = new Padding(4),
            ForeColor = TextColor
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
        voteTotalsGrid.Columns["votes"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        voteTotalsGrid.Columns["percentage"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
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
}
