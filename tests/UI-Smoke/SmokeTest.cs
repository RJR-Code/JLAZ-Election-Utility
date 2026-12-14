#:property TargetFramework=net10.0-windows
#:property PublishAot=false
#:package FlaUI.UIA3@5.0.0

using System.Diagnostics;
using System.Globalization;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.Core.WindowsAPI;
using FlaUI.UIA3;

// Run on an unlocked, interactive Windows desktop. No real election data is used.
if (args.Length != 1 || !File.Exists(args[0]))
{
    Console.Error.WriteLine("Usage: dotnet run --file SmokeTest.cs -- <application.exe>");
    return 2;
}

string directory = Path.Combine(Path.GetTempPath(), "JLAZ-UI-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(directory);
string official = Path.Combine(directory, "official.csv");
string clean = Path.Combine(directory, "clean.csv");
string mixed = Path.Combine(directory, "mixed.csv");
string audit = Path.Combine(directory, "audit.csv");
string summary = Path.Combine(directory, "summary.txt");
int passed = 0;
bool success = false;
string stage = "Launch application";
using var app = Application.Launch(Path.GetFullPath(args[0]));
using var automation = new UIA3Automation();

try
{
    var window = app.GetMainWindow(automation, TimeSpan.FromSeconds(15))
        ?? throw new InvalidOperationException("Main window not found.");
    window.Focus();

    // Generate, then export the actual generated IDs for use as the official file.
    stage = "Generate and export voter IDs";
    Check(!Button("Export CSV").IsEnabled, "ID export initially disabled");
    Check(HasText("0 IDs generated"), "Initial ID count is zero");
    Button("Generate Voter IDs").Click();
    Until(() => HasText("60 IDs generated") && Button("Export CSV").IsEnabled,
        "Generation did not finish");
    Check(true, "Generation displays 60 IDs and enables export");
    SaveFile(Button("Export CSV"), "Export Voter IDs", official);
    string[] idLines = File.ReadAllLines(official);
    Check(idLines.Length == 61 && idLines[0] == "code", "ID CSV header and record count");
    string[] ids = idLines.Skip(1).ToArray();
    Check(ids.Distinct(StringComparer.OrdinalIgnoreCase).Count() == 60,
        "All 60 exported IDs are unique");
    Check(ids.All(id => id.Length == 16 && id.All(c => c is >= 'A' and <= 'Z' or >= '0' and <= '9')),
        "All IDs have the expected length and allowed characters");

    // Three valid votes, including case-insensitive and whitespace-normalized IDs.
    string[] validRows =
    {
        $"2026-01-01,{ids[0]},Batman",
        $"2026-01-01,{ids[1].ToLowerInvariant()},Batman",
        $"2026-01-01, {ids[2]} ,Wonder Woman"
    };
    string[] acceptedIds = { ids[0], ids[1].ToLowerInvariant(), ids[2] };
    const string header = "Timestamp,Voter ID,Selection";
    File.WriteAllLines(clean, new[] { header }.Concat(validRows));
    File.WriteAllLines(mixed, new[] { header }.Concat(validRows).Concat(new[]
    {
        $"2026-01-01,{ids[3]},Superman",
        $"2026-01-01,{ids[3].ToLowerInvariant()},Batman",
        "2026-01-01,NOT-A-VALID-ID,Superman",
        "2026-01-01,,Superman",
        $"2026-01-01,{ids[4]},",
        ",,"
    }));
    byte[] originalOfficial = File.ReadAllBytes(official);
    byte[] originalMixed = File.ReadAllBytes(mixed);

    stage = "Validate Votes initial state and input mapping";
    SelectTab("Validate Votes");
    Check(!Button("Validate Votes").IsEnabled, "Validate initially disabled");
    Check(!Button("Export Audit CSV").IsEnabled && !Button("Export Summary TXT").IsEnabled,
        "Both report exports initially disabled");
    Check(MappingControls().All(c => !c.IsEnabled), "Column selectors initially disabled");
    Browse(0, "Select Official Voter ID File", official);
    Check(!Button("Validate Votes").IsEnabled, "Official IDs alone cannot enable validation");
    Browse(1, "Select Election Submissions File", clean);
    Until(() => MappingControls().All(c => c.IsEnabled), "Column selectors not enabled");
    Check(!Button("Validate Votes").IsEnabled, "Column mapping required");
    SetEligibleCount(60);
    SelectMapping(0, 1);
    SelectMapping(1, 1);
    Check(!Button("Validate Votes").IsEnabled, "Identical column mappings rejected");
    SelectMapping(1, 2);
    Until(() => Button("Validate Votes").IsEnabled, "Valid column mappings did not enable validation");
    Check(true, "Distinct column mappings enable validation");

    stage = "Clean election";
    Button("Validate Votes").Click();
    Until(() => HasText("Validation complete — no flagged ballots."), "Clean election did not complete");
    Check(true, "Clean election reports no flagged ballots");
    Check(HasText(Percent(5)), "Clean election turnout is 5% (3 of 60)");
    Check(HasText("Batman") && HasText("Wonder Woman"), "Both candidates displayed in Vote Totals");
    Check(Button("Export Audit CSV").IsEnabled && Button("Export Summary TXT").IsEnabled,
        "Successful validation enables both exports");

    stage = "Mixed election and result tabs";
    Browse(1, "Select Election Submissions File", mixed);
    Until(() => HasText("No election validated."), "Previous results were not cleared");
    Check(!Button("Export Audit CSV").IsEnabled && !Button("Export Summary TXT").IsEnabled,
        "Replacing submissions invalidates previous exports");
    Check(!Button("Validate Votes").IsEnabled, "Replacing submissions requires remapping");
    SelectMapping(0, 1);
    SelectMapping(1, 2);
    Until(() => Button("Validate Votes").IsEnabled, "Mixed election not ready");
    Button("Validate Votes").Click();
    Until(() => HasText("Provisional results — flagged ballots require review."),
        "Provisional election did not complete");
    Check(true, "Mixed election displays provisional warning");
    Check(HasText(Percent(5)), "Flagged ballots do not inflate turnout");
    Check(HasText("Batman") && HasText("Wonder Woman") && !HasText("Superman"),
        "Vote Totals excludes the candidate with only flagged ballots");
    SelectTab("Flagged Ballots");
    Until(() => HasText("Duplicate voter ID", includeOffscreen: true), "Duplicate reason not displayed in flagged grid");
    Check(HasText("Unauthorized voter ID", true) && HasText("Missing voter ID", true) &&
        HasText("Missing election selection", true), "All four flagging reasons displayed");
    SelectTab("Validated IDs");
    Until(() => acceptedIds.All(id => HasText(id, true)), "Validated ID grid is missing accepted IDs");
    Check(!HasText(ids[3]) && !HasText(ids[4]), "Validated ID grid excludes flagged IDs");
    SelectTab("Vote Totals");

    stage = "Export and independently verify both reports";
    SaveFile(Button("Export Audit CSV"), "Export Administrative Audit", audit);
    SaveFile(Button("Export Summary TXT"), "Export Membership Summary", summary);
    string[] auditRows = File.ReadAllLines(audit);
    Check(auditRows.Length == 9 && auditRows[0] == "CSV Row,Voter ID,Selection,Status,Reasons",
        "Audit contains 8 nonblank submissions and the expected header");
    Check(auditRows.Count(row => row.Contains(",\"Validated\",\"\"")) == 3 &&
        auditRows.Count(row => row.Contains(",\"Flagged\",")) == 5,
        "Audit has exactly 3 validated and 5 flagged ballots");
    Check(auditRows.Count(row => row.Contains("Duplicate voter ID")) == 2 &&
        auditRows.Count(row => row.Contains("Unauthorized voter ID")) == 1 &&
        auditRows.Count(row => row.Contains("Missing voter ID")) == 1 &&
        auditRows.Count(row => row.Contains("Missing election selection")) == 1,
        "Audit records each expected flagging reason, including both duplicate submissions");
    string[] report = File.ReadAllLines(summary);
    string[] expected =
    {
        "Eligible voters: 60", "Authorized IDs: 60", "Total submissions: 8",
        "Validated ballots: 3", "Flagged ballots: 5", "Voter turnout: " + Percent(5),
        "STATUS: PROVISIONAL - Flagged ballots require review.",
        "Batman: 2 (" + Percent(200m / 3) + ")",
        "Wonder Woman: 1 (" + Percent(100m / 3) + ")"
    };
    Check(expected.All(line => report.Contains(line)), "Summary statistics, vote counts and percentages correct");
    int start = Array.IndexOf(report, "VALIDATED VOTER IDS");
    Check(start >= 0 && report.Skip(start + 2).Where(line => line.Length > 0)
        .SequenceEqual(acceptedIds.OrderBy(id => id, StringComparer.OrdinalIgnoreCase)),
        "Membership report contains exactly the three validated IDs in sorted order");
    Check(!report.Any(line => line.Contains("NOT-A-VALID-ID") || line.Contains("Superman")),
        "Membership report excludes rejected ballot details");
    Check(File.ReadAllBytes(official).SequenceEqual(originalOfficial) &&
        File.ReadAllBytes(mixed).SequenceEqual(originalMixed), "Original input files unchanged");

    stage = "Change voter count and verify results reset";
    SetEligibleCount(59);
    Until(() => HasText("No election validated."), "Changing voter count did not clear results");
    Check(!Button("Export Audit CSV").IsEnabled && !Button("Export Summary TXT").IsEnabled,
        "Changing eligible voters disables stale report exports");

    success = true;
    Console.WriteLine($"\nUI WORKFLOW PASSED — {passed} checks.");
    return 0;

    // Helpers scope searches to the application's current window, not other apps.
    AutomationElement Button(string name) => Find(() => window.FindFirstDescendant(
        cf => cf.ByText(name).And(cf.ByControlType(ControlType.Button))), $"Button: {name}");

    bool HasText(string text, bool includeOffscreen = false) => window.FindAllDescendants().Any(e =>
        (includeOffscreen || !e.IsOffscreen) && (e.Name == text ||
            (e.Patterns.Value.IsSupported && e.Patterns.Value.Pattern.Value.ValueOrDefault == text) ||
            (e.Patterns.LegacyIAccessible.IsSupported &&
             e.Patterns.LegacyIAccessible.Pattern.Value.ValueOrDefault == text)));

    void SelectTab(string name)
    {
        var tab = Find(() => window.FindFirstDescendant(
            cf => cf.ByText(name).And(cf.ByControlType(ControlType.TabItem))), $"Tab: {name}");
        tab.Click();
        Wait.UntilInputIsProcessed();
    }

    AutomationElement[] MappingControls()
    {
        var controls = window.FindAllDescendants(cf => cf.ByControlType(ControlType.ComboBox))
            .Where(e => !e.IsOffscreen).OrderBy(e => e.BoundingRectangle.Top).ToArray();
        if (controls.Length != 2)
            throw new InvalidOperationException($"Expected two visible mapping controls, found {controls.Length}.");
        return controls;
    }

    void SelectMapping(int control, int item)
    {
        // Keyboard input avoids WinForms owner-drawn combo selection pattern quirks.
        var combo = MappingControls()[control];
        combo.Focus();
        Keyboard.Type(VirtualKeyShort.HOME);
        for (int i = 0; i < item; i++) Keyboard.Type(VirtualKeyShort.DOWN);
        Wait.UntilInputIsProcessed();
    }

    void SetEligibleCount(int count)
    {
        var settings = Find(() => window.FindFirstDescendant(
            cf => cf.ByText("Election Validation Settings")), "Election settings group");
        var edit = Find(() => settings.FindAllDescendants(cf => cf.ByControlType(ControlType.Edit))
            .FirstOrDefault(e => !e.IsOffscreen && e.Patterns.Value.IsSupported &&
                !e.Patterns.Value.Pattern.IsReadOnly.ValueOrDefault), "Eligible voter count input");
        edit.Focus();
        Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_A);
        Keyboard.Type(count.ToString(CultureInfo.InvariantCulture));
        Keyboard.Type(VirtualKeyShort.TAB);
        Wait.UntilInputIsProcessed();
    }

    void Browse(int index, string title, string path)
    {
        var buttons = window.FindAllDescendants(cf => cf.ByText("Browse...")
            .And(cf.ByControlType(ControlType.Button))).Where(e => !e.IsOffscreen)
            .OrderBy(e => e.BoundingRectangle.Top).ToArray();
        if (buttons.Length != 2) throw new InvalidOperationException("Expected two Browse buttons.");
        FileDialog(buttons[index], title, path);
        Until(() => HasText(path), $"Selected input path not displayed: {path}");
    }

    Window Dialog(string title) => Find(() => app.GetAllTopLevelWindows(automation)
        .Concat(window.ModalWindows).FirstOrDefault(w => w.Name == title), $"Dialog: {title}");

    void FileDialog(AutomationElement button, string title, string path)
    {
        button.Click(); // Physical click avoids blocking on modal UIA Invoke.
        var dialog = Dialog(title);
        dialog.Focus();
        Keyboard.TypeSimultaneously(VirtualKeyShort.ALT, VirtualKeyShort.KEY_N);
        Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_A);
        Keyboard.Type(path);
        Keyboard.Type(VirtualKeyShort.RETURN);
        Until(() => !app.GetAllTopLevelWindows(automation).Concat(window.ModalWindows)
            .Any(w => w.Name == title), $"File dialog did not close: {title}");
    }

    void SaveFile(AutomationElement button, string title, string path)
    {
        FileDialog(button, title, path);
        var completed = Dialog("Export Complete");
        Find(() => completed.FindFirstDescendant(cf => cf.ByText("OK")
            .And(cf.ByControlType(ControlType.Button))), "Export confirmation OK").Click();
        Until(() => File.Exists(path), "Exported file not found: " + path);
        Until(() => !app.GetAllTopLevelWindows(automation).Concat(window.ModalWindows)
            .Any(w => w.Name == "Export Complete"), "Export confirmation did not close");
    }
}
catch (Exception ex)
{
    Console.Error.WriteLine($"\nFAIL during {stage}: {ex.Message}");
    Console.Error.WriteLine($"{passed} checks passed before failure. Synthetic files retained: {directory}");
    return 1;
}
finally
{
    app.Close();
    if (success) Directory.Delete(directory, recursive: true);
}

void Check(bool condition, string description)
{
    if (!condition) throw new InvalidOperationException(description);
    passed++;
    Console.WriteLine($"PASS: {description}");
}

static string Percent(decimal value) => $"{value:N2}%";

static T Find<T>(Func<T?> probe, string description) where T : class
{
    T? value = null;
    Until(() => (value = probe()) != null, "Not found: " + description);
    return value!;
}

static void Until(Func<bool> predicate, string description)
{
    var clock = Stopwatch.StartNew();
    while (clock.Elapsed < TimeSpan.FromSeconds(10))
    {
        if (predicate()) return;
        Thread.Sleep(100);
    }
    throw new TimeoutException(description);
}
