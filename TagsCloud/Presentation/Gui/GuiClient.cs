using System.Drawing;
using TagsCloud.Application.Abstractions;
using TagsCloud.Application.Services;
using TagsCloud.Domain;

namespace TagsCloud.Presentation.Gui;

public sealed class GuiClient(TagCloudGenerator generator) : IClient
{
    public Task RunAsync(string[] args)
    {
        using var form = new Form { Text = "Tags Cloud", Width = 1000, Height = 760 };
        var controls = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 56 };
        var input = new TextBox { Width = 260, Text = "words.txt" };
        var output = new TextBox { Width = 220, Text = "cloud.png" };
        var algorithm = new ComboBox { Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
        algorithm.Items.AddRange(new object[] { "circular", "grid" });
        algorithm.SelectedIndex = 0;
        var generate = new Button { Text = "Generate" };
        var preview = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom };
        controls.Controls.AddRange(new Control[] { new Label { Text = "Input" }, input, new Label { Text = "Output" }, output, algorithm, generate });
        form.Controls.Add(preview);
        form.Controls.Add(controls);
        generate.Click += (_, _) =>
        {
            var settings = new CloudSettings(new ImageSettings(new Size(1200, 800), "Arial", 12, 64, Color.White, 24), new[] { Color.DarkSlateBlue, Color.IndianRed, Color.Teal });
            var result = generator.Generate(new GenerationRequest(new SourceSettings(input.Text), output.Text, algorithm.Text, "png", settings));
            using var image = Image.FromFile(result.OutputPath);
            preview.Image?.Dispose();
            preview.Image = new Bitmap(image);
        };
        System.Windows.Forms.Application.Run(form);
        return Task.CompletedTask;
    }
}
