using JLAZ.ElectionUtility.Models;
using static JLAZ.ElectionUtility.Forms.ControlFactory;

namespace JLAZ.ElectionUtility.Forms;

partial class GenerateIdsControl
{
    private TableLayoutPanel generateIdsLayout = null!;
    private GroupBox voterIdSettingsGroup = null!;
    private GroupBox generatedIdsGroup = null!;
    private TableLayoutPanel voterIdSettingsLayout = null!;
    private NumericUpDown idCountInput = null!;
    private NumericUpDown idLengthInput = null!;
    private TextBox allowedLettersInput = null!;
    private TextBox allowedNumbersInput = null!;
    private ComboBox positionalRuleCountInput = null!;
    private FlowLayoutPanel rule1Panel = null!;
    private FlowLayoutPanel rule2Panel = null!;
    private NumericUpDown rule1PositionInput = null!;
    private NumericUpDown rule2PositionInput = null!;
    private TextBox rule1CharacterInput = null!;
    private TextBox rule2CharacterInput = null!;
    private Label ruleExplanationLabel = null!;
    private Button generateIdsButton = null!;
    private ListBox generatedIdsList = null!;
    private Label generatedIdsCountLabel = null!;
    private Button exportIdsButton = null!;

    private void InitializeComponent()
    {
        AutoScaleMode = AutoScaleMode.Inherit;
        Dock = DockStyle.Fill;
        TabStop = false;

        generateIdsLayout = CreateTableLayout(2, 1, padding: 4);
        AddPercentColumns(generateIdsLayout, 50, 50);

        InitializeVoterIdSettings();
        InitializeGeneratedIds();

        generateIdsLayout.Controls.Add(voterIdSettingsGroup, 0, 0);
        generateIdsLayout.Controls.Add(generatedIdsGroup, 1, 0);
        Controls.Add(generateIdsLayout);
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
            ForeColor = TextColor,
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
            IntegralHeight = false,
            BorderStyle = BorderStyle.FixedSingle
        };
        generatedIdsCountLabel = CreateLabel("0 IDs generated");
        generatedIdsCountLabel.Margin = new Padding(3, 5, 3, 5);
        exportIdsButton = CreateActionButton("Export CSV");
        exportIdsButton.Dock = DockStyle.Fill;

        generatedIdsLayout.Controls.Add(generatedIdsList, 0, 0);
        generatedIdsLayout.Controls.Add(generatedIdsCountLabel, 0, 1);
        generatedIdsLayout.Controls.Add(exportIdsButton, 0, 2);
        generatedIdsGroup.Controls.Add(generatedIdsLayout);
    }
}
