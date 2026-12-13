using TagsCloud.Application.Services;

namespace TagsCloud.Presentation.Gui;

public sealed class PreviewPanel
{
    public Control Control => _container;

    private readonly TagCloudGenerator _generator;
    private readonly SettingsPanel _settingsPanel;

    private readonly Panel _container;
    private readonly PictureBox _preview;

    public PreviewPanel(
        TagCloudGenerator generator,
        SettingsPanel settingsPanel)
    {
        _generator = generator;
        _settingsPanel = settingsPanel;

        _preview = new PictureBox
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom
        };

        var generate = new Button
        {
            Text = "Generate",
            Width = 120,
            Height = 30
        };

        generate.Click += Generate;

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 40,
            Padding = new Padding(6)
        };

        buttonPanel.Controls.Add(generate);

        _container = new Panel
        {
            Dock = DockStyle.Fill
        };

        _container.Controls.Add(_preview);
        _container.Controls.Add(buttonPanel);
    }

    private void Generate(object? sender, EventArgs e)
    {
        try
        {
            var request = _settingsPanel.GetRequest();
            var result = _generator.Generate(request);

            using var image = Image.FromFile(result.OutputPath);

            _preview.Image?.Dispose();
            _preview.Image = new Bitmap(image);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                _container,
                ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}