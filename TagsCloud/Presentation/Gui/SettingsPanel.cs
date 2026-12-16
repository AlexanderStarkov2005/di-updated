using TagsCloud.Domain;

namespace TagsCloud.Presentation.Gui;

public sealed class SettingsPanel
{
    public Control Control => _panel;

    private readonly TableLayoutPanel _panel;

    private readonly TextBox _input;
    private readonly TextBox _output;
    private readonly ComboBox _algorithm;
    private readonly ComboBox _format;

    private readonly NumericUpDown _width;
    private readonly NumericUpDown _height;
    private readonly TextBox _font;
    private readonly NumericUpDown _minSize;
    private readonly NumericUpDown _maxSize;
    private readonly NumericUpDown _padding;

    private readonly Button _backgroundButton;
    private readonly TextBox _palette;

    private Color _background = Color.White;

    public SettingsPanel()
    {
        _input = new TextBox { Width = 220, Text = "words.txt" };
        _output = new TextBox { Width = 200, Text = "cloud.png" };

        _algorithm = new ComboBox
        {
            Width = 110,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _algorithm.Items.AddRange(new object[] { "circular", "grid" });
        _algorithm.SelectedIndex = 0;

        _format = new ComboBox
        {
            Width = 80,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _format.Items.AddRange(new object[] { ".png", ".jpg" });
        _format.SelectedIndex = 0;

        _width = new NumericUpDown
        {
            Width = 80,
            Minimum = 100,
            Maximum = 5000,
            Value = 1200
        };

        _height = new NumericUpDown
        {
            Width = 80,
            Minimum = 100,
            Maximum = 5000,
            Value = 800
        };

        _font = new TextBox { Width = 120, Text = "Arial" };

        _minSize = new NumericUpDown
        {
            Width = 60,
            Minimum = 1,
            Maximum = 500,
            Value = 12
        };

        _maxSize = new NumericUpDown
        {
            Width = 60,
            Minimum = 1,
            Maximum = 500,
            Value = 64
        };
        
        _minSize.ValueChanged += (_, _) =>
        {
            _maxSize.Minimum = _minSize.Value;
        };

        _maxSize.ValueChanged += (_, _) =>
        {
            _minSize.Maximum = _maxSize.Value;
        };

        _padding = new NumericUpDown
        {
            Width = 60,
            Minimum = 0,
            Maximum = 200,
            Value = 24
        };

        _backgroundButton = new Button
        {
            Width = 80,
            Text = "Background",
            BackColor = _background
        };
        _backgroundButton.Click += SelectBackground;

        _palette = new TextBox
        {
            Width = 320,
            Text = "DarkSlateBlue, IndianRed, Teal",
            PlaceholderText = "Цвета через запятую (имя или #RRGGBB)"
        };

        _panel = BuildPanel();
    }

    private TableLayoutPanel BuildPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 8,
            RowCount = 3,
            Padding = new Padding(6)
        };

        void AddRow(int row, params Control[] controls)
        {
            for (var i = 0; i < controls.Length; i++)
                panel.Controls.Add(controls[i], i, row);
        }

        AddRow(0,
            new Label { Text = "Input", AutoSize = true }, _input,
            new Label { Text = "Output", AutoSize = true }, _output,
            new Label { Text = "Algorithm", AutoSize = true }, _algorithm,
            new Label { Text = "Format", AutoSize = true }, _format);

        AddRow(1,
            new Label { Text = "Width", AutoSize = true }, _width,
            new Label { Text = "Height", AutoSize = true }, _height,
            new Label { Text = "Font", AutoSize = true }, _font,
            new Label { Text = "Min/Max size", AutoSize = true },
            new FlowLayoutPanel
            {
                AutoSize = true,
                WrapContents = false,
                Controls = { _minSize, _maxSize }
            });

        AddRow(2,
            new Label { Text = "Padding", AutoSize = true }, _padding,
            new Label { Text = "Background", AutoSize = true }, _backgroundButton,
            new Label { Text = "Palette", AutoSize = true }, _palette);

        return panel;
    }

    private void SelectBackground(object? sender, EventArgs e)
    {
        using var dialog = new ColorDialog { Color = _background };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            _background = dialog.Color;
            _backgroundButton.BackColor = _background;
        }
    }

    public GenerationRequest GetRequest()
    {
        var colors = PaletteParser.Parse(_palette.Text);

        var settings = new CloudSettings(
            new ImageSettings(
                new Size((int)_width.Value, (int)_height.Value),
                _font.Text,
                (int)_minSize.Value,
                (int)_maxSize.Value,
                _background,
                (int)_padding.Value),
            colors);

        return new GenerationRequest(
            new SourceSettings(_input.Text),
            _output.Text,
            _algorithm.Text,
            _format.Text,
            settings);
    }
}