#nullable enable
namespace JLAZ.ElectionUtility.Forms;

partial class MainForm
{
    private void InitializeComponent()
    {
        BackColor = ControlFactory.Surface;
        TabControl mainTabControl = new TabControl
        {
            Dock = DockStyle.Fill,
            Padding = new Point(12, 5)
        };
        TabPage generateIdsTab = new TabPage("Generate Voter IDs");
        TabPage validateVotesTab = new TabPage("Validate Votes");
        foreach (TabPage tab in new[] { generateIdsTab, validateVotesTab })
        {
            tab.UseVisualStyleBackColor = false;
            tab.BackColor = ControlFactory.Surface;
        }

        generateIdsTab.Controls.Add(new GenerateIdsControl());
        validateVotesTab.Controls.Add(new ValidateVotesControl());
        mainTabControl.TabPages.AddRange(new[] { generateIdsTab, validateVotesTab });

        Controls.Add(mainTabControl);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1024, 960);
        MinimumSize = new Size(640, 480);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "JLAZ Election Utility";

        using Stream? iconStream = typeof(MainForm).Assembly.GetManifestResourceStream(
            "JLAZ.ElectionUtility.AppIcon.ico");
        if (iconStream != null)
        {
            using Icon appIcon = new Icon(iconStream);
            Icon = (Icon)appIcon.Clone();
        }
    }
}
