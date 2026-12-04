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
        mainTabControl.Dock = DockStyle.Fill;
        mainTabControl.TabPages.Add(generateIdsTab);
        mainTabControl.TabPages.Add(validateVotesTab);
        Controls.Add(mainTabControl);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        MinimumSize = new Size(640, 360);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "JLAZ Election Utility";
    }

    #endregion
}
