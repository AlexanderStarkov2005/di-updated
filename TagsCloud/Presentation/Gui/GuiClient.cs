using TagsCloud.Application.Abstractions;
using TagsCloud.Application.Services;

namespace TagsCloud.Presentation.Gui;

public sealed class GuiClient(TagCloudGenerator generator) : IClient
{
    public Task RunAsync(string[] args)
    {
        using var form = new Form
        {
            Text = "Tags Cloud",
            Width = 1300,
            Height = 820
        };

        var settingsPanel = new SettingsPanel();
        var previewPanel = new PreviewPanel(generator, settingsPanel);

        form.Controls.Add(previewPanel.Control);
        form.Controls.Add(settingsPanel.Control);

        System.Windows.Forms.Application.Run(form);

        return Task.CompletedTask;
    }
}