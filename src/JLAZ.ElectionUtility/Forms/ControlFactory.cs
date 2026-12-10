namespace JLAZ.ElectionUtility.Forms;

internal static class ControlFactory
{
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
        return new Label { Text = text, AutoSize = true };
    }

    internal static GroupBox CreateGroupBox(string text)
    {
        return new GroupBox { Text = text, Dock = DockStyle.Fill };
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
        return new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Dock = DockStyle.Fill,
            Enabled = enabled
        };
    }

    internal static Button CreateActionButton(string text, bool enabled = false)
    {
        return new Button { Text = text, Height = 35, Enabled = enabled };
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
        browseButton = new Button { Text = "Browse...", AutoSize = true };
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
