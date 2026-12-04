namespace JLAZ.ElectionUtility.Forms;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();

        // Connect input change events
        positionalRuleCountInput.SelectedIndexChanged += UpdateRuleVisibility;
        idLengthInput.ValueChanged += UpdateRulePositionLimits;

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
}