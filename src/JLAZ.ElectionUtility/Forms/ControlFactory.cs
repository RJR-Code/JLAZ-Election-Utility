namespace JLAZ.ElectionUtility.Forms;

internal static class ControlFactory
{
    // Shared visual palette. Use system colors in Windows high contrast mode.
    internal static Color Surface => SystemInformation.HighContrast
        ? SystemColors.Control : Color.FromArgb(224, 234, 243);
    internal static Color PanelSurface => Surface;
    internal static Color TextColor => SystemInformation.HighContrast
        ? SystemColors.ControlText : Color.FromArgb(30, 41, 59);
    internal static Color MutedText => SystemInformation.HighContrast
        ? SystemColors.ControlText : Color.FromArgb(65, 75, 85);
    internal static Color WarningText => SystemInformation.HighContrast
        ? SystemColors.ControlText : Color.DarkOrange;
    internal static Color SuccessText => SystemInformation.HighContrast
        ? SystemColors.ControlText : Color.FromArgb(22, 101, 52);
    internal static Color SummarySurface => Surface;
    private static readonly Color Accent = Color.FromArgb(190, 218, 241);

    // Shared control factories and layout operations.
    internal static TableLayoutPanel CreateTableLayout(int columns, int rows,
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

    internal static void AddPercentColumns(TableLayoutPanel layout, params float[] widths)
    {
        foreach (float width in widths)
        {
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
        }
    }

    internal static void AddAutoSizeRows(TableLayoutPanel layout)
    {
        while (layout.RowStyles.Count < layout.RowCount)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }
    }

    internal static void AddFullWidth(TableLayoutPanel layout, Control control, int row)
    {
        layout.Controls.Add(control, 0, row);
        layout.SetColumnSpan(control, layout.ColumnCount);
    }

    internal static void AddLabeledInput(TableLayoutPanel layout, int row,
        string text, Control input)
    {
        Label label = CreateLabel(text);
        label.Anchor = AnchorStyles.Left;
        layout.Controls.Add(label, 0, row);
        layout.Controls.Add(input, 1, row);
    }

    internal static Label CreateLabel(string text)
    {
        return new Label { Text = text, AutoSize = true, ForeColor = TextColor };
    }

    internal static GroupBox CreateGroupBox(string text)
    {
        return new GroupBox
        {
            Text = text,
            Dock = DockStyle.Fill,
            BackColor = PanelSurface,
            ForeColor = TextColor,
            Margin = new Padding(4)
        };
    }

    internal static Panel CreateScrollPanel(Control content)
    {
        Panel panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        panel.Controls.Add(content);
        return panel;
    }

    internal static FlowLayoutPanel CreateFlowPanel()
    {
        return new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            WrapContents = true
        };
    }

    internal static NumericUpDown CreateNumericInput(decimal minimum,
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

    internal static ComboBox CreateDropdown(bool enabled)
    {
        ComboBox dropdown = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Standard,
            Dock = DockStyle.Fill,
            DrawMode = DrawMode.OwnerDrawFixed,
            Enabled = enabled
        };

        void UpdateAppearance()
        {
            dropdown.BackColor = dropdown.Enabled ? SystemColors.Window : SystemColors.Control;
            dropdown.ForeColor = dropdown.Enabled ? SystemColors.WindowText : SystemColors.GrayText;
            dropdown.Invalidate();
        }

        dropdown.EnabledChanged += (_, _) => UpdateAppearance();
        dropdown.DrawItem += (_, e) => DrawDropdownItem(dropdown, e);
        UpdateAppearance();
        return dropdown;
    }

    // Keep the native arrow and selection behavior, but paint a clear input surface.
    private static void DrawDropdownItem(ComboBox dropdown, DrawItemEventArgs e)
    {
        bool editArea = (e.State & DrawItemState.ComboBoxEdit) != 0;
        bool selected = dropdown.Enabled && !editArea &&
            (e.State & DrawItemState.Selected) != 0;
        Color background = !dropdown.Enabled ? SystemColors.Control :
            selected ? SystemColors.Highlight : SystemColors.Window;
        Color foreground = !dropdown.Enabled ? SystemColors.GrayText :
            selected ? SystemColors.HighlightText : SystemColors.WindowText;

        using SolidBrush brush = new SolidBrush(background);
        e.Graphics.FillRectangle(brush, e.Bounds);
        if (e.Index >= 0 && e.Index < dropdown.Items.Count)
        {
            TextRenderer.DrawText(e.Graphics,
                dropdown.GetItemText(dropdown.Items[e.Index]), dropdown.Font,
                e.Bounds, foreground, TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        e.DrawFocusRectangle();
    }

    internal static Button CreateActionButton(string text, bool enabled = false)
    {
        return new RoundedButton { Text = text, Height = 35, Enabled = enabled };
    }

    internal static Button CreateCenteredButton(string text)
    {
        Button button = CreateActionButton(text);
        button.Anchor = AnchorStyles.None;
        button.Width = 200;
        return button;
    }

    internal static void AddFileSelection(TableLayoutPanel layout, int row, string text,
        out TextBox pathInput, out Button browseButton)
    {
        pathInput = new TextBox { ReadOnly = true, Dock = DockStyle.Fill };
        browseButton = new RoundedButton { Text = "Browse...", AutoSize = true };
        AddFullWidth(layout, CreateLabel(text), row);
        layout.Controls.Add(pathInput, 0, row + 1);
        layout.Controls.Add(browseButton, 1, row + 1);
    }

    internal static FlowLayoutPanel CreateRulePanel(int ruleNumber, decimal maximum,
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

    internal static DataGridView CreateResultsGrid(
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

        if (!SystemInformation.HighContrast)
        {
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(218, 225, 233);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(228, 235, 243);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextColor;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(228, 235, 243);
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextColor;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = TextColor;
            grid.DefaultCellStyle.SelectionBackColor = Accent;
            grid.DefaultCellStyle.SelectionForeColor = TextColor;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(241, 242, 243);
        }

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
