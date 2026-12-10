namespace JLAZ.ElectionUtility.Forms;

partial class MainForm
{
    private void InitializeComponent()
    {
        TabControl mainTabControl = new TabControl { Dock = DockStyle.Fill };
        TabPage generateIdsTab = new TabPage("Generate Voter IDs");
        TabPage validateVotesTab = new TabPage("Validate Votes");

        generateIdsTab.Controls.Add(new GenerateIdsControl());
        validateVotesTab.Controls.Add(new ValidateVotesControl());
        mainTabControl.TabPages.AddRange(new[] { generateIdsTab, validateVotesTab });

        Controls.Add(mainTabControl);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1024, 768);
        MinimumSize = new Size(640, 480);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "JLAZ Election Utility";
    }
}
