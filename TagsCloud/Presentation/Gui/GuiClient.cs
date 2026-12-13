using TagsCloud.Application.Abstractions;
using TagsCloud.Application.Services;
using TagsCloud.Domain;

namespace TagsCloud.Presentation.Gui;

public sealed class GuiClient(TagCloudGenerator generator) : IClient
{
    public Task RunAsync(string[] args)
    {
        using var form = new Form { Text = "Tags Cloud", Width = 1100, Height = 820 };
        
        var input = new TextBox { Width = 220, Text = "words.txt" };
        var output = new TextBox { Width = 200, Text = "cloud.png" };
        var algorithm = new ComboBox { Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
        algorithm.Items.AddRange(new object[] { "circular", "grid" });
        algorithm.SelectedIndex = 0;
        var format = new ComboBox { Width = 80, DropDownStyle = ComboBoxStyle.DropDownList };
        format.Items.AddRange(new object[] { "png", "jpeg" });
        format.SelectedIndex = 0;
        
        var widthBox = new NumericUpDown { Width = 80, Minimum = 100, Maximum = 5000, Value = 1200 };
        var heightBox = new NumericUpDown { Width = 80, Minimum = 100, Maximum = 5000, Value = 800 };
        var fontBox = new TextBox { Width = 120, Text = "Arial" };
        var minSizeBox = new NumericUpDown { Width = 60, Minimum = 1, Maximum = 500, Value = 12 };
        var maxSizeBox = new NumericUpDown { Width = 60, Minimum = 1, Maximum = 500, Value = 64 };
        var paddingBox = new NumericUpDown { Width = 60, Minimum = 0, Maximum = 200, Value = 24 };
        var backgroundButton = new Button { Width = 80, Text = "Background", BackColor = Color.White };
        var background = Color.White;
        backgroundButton.Click += (_, _) =>
        {
            using var dialog = new ColorDialog { Color = background };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                background = dialog.Color;
                backgroundButton.BackColor = background;
            }
        };
        
        var paletteBox = new TextBox
        {
            Width = 320,
            Text = "DarkSlateBlue, IndianRed, Teal",
            PlaceholderText = "Цвета через запятую (имя или #RRGGBB)"
        };
        
        var settingsPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 8,
            Padding = new Padding(6),
            RowCount = 3
        };

        void AddRow(int row, params Control[] controls)
        {
            for (var i = 0; i < controls.Length; i++)
                settingsPanel.Controls.Add(controls[i], i, row);
        }

        AddRow(0,
            new Label { Text = "Input", AutoSize = true }, input,
            new Label { Text = "Output", AutoSize = true }, output,
            new Label { Text = "Algorithm", AutoSize = true }, algorithm,
            new Label { Text = "Format", AutoSize = true }, format);

        AddRow(1,
            new Label { Text = "Width", AutoSize = true }, widthBox,
            new Label { Text = "Height", AutoSize = true }, heightBox,
            new Label { Text = "Font", AutoSize = true }, fontBox,
            new Label { Text = "Min/Max size", AutoSize = true },
            new FlowLayoutPanel { AutoSize = true, WrapContents = false, Controls = { minSizeBox, maxSizeBox } });

        AddRow(2,
            new Label { Text = "Padding", AutoSize = true }, paddingBox,
            new Label { Text = "Background", AutoSize = true }, backgroundButton,
            new Label { Text = "Palette", AutoSize = true }, paletteBox);
        
        var generate = new Button { Text = "Generate", Width = 120, Height = 30 };
        var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(6) };
        buttonPanel.Controls.Add(generate);

        var preview = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom };
        
        form.Controls.Add(preview);
        form.Controls.Add(buttonPanel);
        form.Controls.Add(settingsPanel);

        generate.Click += (_, _) =>
        {
            try
            {
                var colors = ParsePalette(paletteBox.Text);
                var settings = new CloudSettings(
                    new ImageSettings(
                        new Size((int)widthBox.Value, (int)heightBox.Value),
                        fontBox.Text,
                        (int)minSizeBox.Value,
                        (int)maxSizeBox.Value,
                        background,
                        (int)paddingBox.Value),
                    colors);

                var request = new GenerationRequest(
                    new SourceSettings(input.Text),
                    output.Text,
                    algorithm.Text,
                    format.Text,
                    settings);

                var result = generator.Generate(request);

                using var image = Image.FromFile(result.OutputPath);
                preview.Image?.Dispose();
                preview.Image = new Bitmap(image);
            }
            catch (Exception ex)
            {
                MessageBox.Show(form, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        System.Windows.Forms.Application.Run(form);
        return Task.CompletedTask;
    }

    private static Color[] ParsePalette(string text)
    {
        var colors = text
            .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(ParseColor)
            .ToArray();

        if (colors.Length == 0)
            throw new InvalidOperationException("Палитра не может быть пустой.");

        return colors;
    }

    private static Color ParseColor(string value)
    {
        if (value.StartsWith('#') && value.Length == 7)
            return ColorTranslator.FromHtml(value);
        
        return Color.FromName(value) is { IsKnownColor: true } known
            ? known
            : throw new InvalidOperationException($"Неизвестный цвет: {value}");
    }
}